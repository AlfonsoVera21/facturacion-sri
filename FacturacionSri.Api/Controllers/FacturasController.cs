using System.Xml.Linq;
using FacturacionSri.Application.Abstractions.Subscriptions;
using FacturacionSri.Domain.Entities;
using FacturacionSri.Domain.Enums;
using FacturacionSri.DTOs;
using FacturacionSri.Infrastructure.Email;
using FacturacionSri.Infrastructure.Persistence;
using FacturacionSri.Sri.Autorizacion;
using FacturacionSri.Sri.Envio;
using FacturacionSri.Sri.Firma;
using FacturacionSri.Sri.Pdf;
using FacturacionSri.Sri.Xml;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FacturacionSri.Controllers;

[ApiController]
[Route("api/facturas")]
public class FacturasController(
    AppDbContext context,
    ISubscriptionService subscriptionService,
    ClaveAccesoGenerator claveAccesoGenerator,
    FacturaXmlGenerator facturaXmlGenerator,
    FirmaXmlService firmaXmlService,
    SriRecepcionService sriRecepcionService,
    SriAutorizacionService sriAutorizacionService,
    FacturaPdfService facturaPdfService,
    EmailService emailService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] Guid empresaId, CancellationToken cancellationToken)
    {
        var facturas = await context.Facturas
            .Include(f => f.Cliente)
            .Where(f => f.EmpresaId == empresaId)
            .OrderByDescending(f => f.FechaEmision)
            .Select(f => new
            {
                f.Id,
                f.Numero,
                f.ClaveAcceso,
                Cliente = f.Cliente.RazonSocial,
                f.FechaEmision,
                f.Total,
                EstadoSri = f.EstadoSri.ToString(),
                f.NumeroAutorizacion
            })
            .ToListAsync(cancellationToken);

        return Ok(facturas);
    }

    [HttpPost("emitir")]
    public async Task<IActionResult> Emitir(EmitirFacturaRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var fecha = DateTime.UtcNow;
            await subscriptionService.ValidarPuedeFacturarAsync(request.EmpresaId, fecha, cancellationToken);

            var empresa = await context.Empresas.FirstOrDefaultAsync(e => e.Id == request.EmpresaId && e.Activa, cancellationToken);
            if (empresa is null)
            {
                return BadRequest("La empresa no existe o esta inactiva.");
            }

            var cliente = await context.Clientes.FirstOrDefaultAsync(
                c => c.Id == request.ClienteId && c.EmpresaId == request.EmpresaId && c.Activo,
                cancellationToken);
            if (cliente is null)
            {
                return BadRequest("El cliente no existe para esta empresa.");
            }

            if (request.Detalles.Count == 0)
            {
                return BadRequest("La factura debe tener al menos un detalle.");
            }

            var secuencial = empresa.SecuencialActual.ToString("000000000");
            var serie = empresa.CodigoEstablecimiento + empresa.PuntoEmision;
            var numero = $"{empresa.CodigoEstablecimiento}-{empresa.PuntoEmision}-{secuencial}";
            var clave = claveAccesoGenerator.Generar(
                fecha,
                "01",
                empresa.Ruc,
                ((int)empresa.Ambiente).ToString(),
                serie,
                secuencial,
                empresa.SecuencialActual.ToString());

            var factura = new Factura
            {
                Id = Guid.NewGuid(),
                EmpresaId = empresa.Id,
                Empresa = empresa,
                ClienteId = cliente.Id,
                Cliente = cliente,
                Numero = numero,
                ClaveAcceso = clave,
                FechaEmision = fecha,
                EstadoSri = EstadoFacturaSri.Pendiente
            };

            foreach (var item in request.Detalles)
            {
                Producto? producto = null;
                if (item.ProductoId.HasValue)
                {
                    producto = await context.Productos.FirstOrDefaultAsync(
                        p => p.Id == item.ProductoId && p.EmpresaId == request.EmpresaId && p.Activo,
                        cancellationToken);
                }

                var codigo = item.Codigo ?? producto?.Codigo ?? throw new InvalidOperationException("El detalle requiere codigo.");
                var descripcion = item.Descripcion ?? producto?.Nombre ?? throw new InvalidOperationException("El detalle requiere descripcion.");
                var precio = item.PrecioUnitario > 0 ? item.PrecioUnitario : producto?.PrecioUnitario ?? 0m;
                var porcentajeIva = item.PorcentajeIva >= 0 ? item.PorcentajeIva : producto?.PorcentajeIva ?? 0m;
                var subtotal = Math.Round(item.Cantidad * precio - item.Descuento, 2);
                var iva = Math.Round(subtotal * porcentajeIva / 100m, 2);

                factura.Detalles.Add(new FacturaDetalle
                {
                    Id = Guid.NewGuid(),
                    ProductoId = producto?.Id,
                    Codigo = codigo,
                    Descripcion = descripcion,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = precio,
                    Descuento = item.Descuento,
                    PorcentajeIva = porcentajeIva,
                    Subtotal = subtotal,
                    ValorIva = iva,
                    Total = subtotal + iva
                });
            }

            factura.SubtotalSinImpuestos = factura.Detalles.Sum(d => d.Subtotal);
            factura.Iva = factura.Detalles.Sum(d => d.ValorIva);
            factura.Total = factura.Detalles.Sum(d => d.Total);

            var xml = facturaXmlGenerator.Generar(empresa, cliente, factura);
            factura.XmlGenerado = xml.ToString(SaveOptions.DisableFormatting);

            var password = empresa.CertificadoPasswordProtegida ?? string.Empty;
            var certificadoRuta = empresa.CertificadoRuta ?? string.Empty;
            var firmado = firmaXmlService.Firmar(factura.XmlGenerado, certificadoRuta, password);
            factura.XmlFirmado = firmado.OuterXml;

            context.Facturas.Add(factura);

            var recepcion = await sriRecepcionService.EnviarAsync(factura.XmlFirmado, cancellationToken);
            factura.EstadoSri = recepcion.Estado == "RECIBIDA" ? EstadoFacturaSri.Recibida : EstadoFacturaSri.Devuelta;
            factura.MensajeSri = recepcion.Mensaje;

            if (factura.EstadoSri == EstadoFacturaSri.Recibida)
            {
                var autorizacion = await sriAutorizacionService.ConsultarAsync(factura.ClaveAcceso, cancellationToken);
                factura.NumeroAutorizacion = autorizacion.NumeroAutorizacion;
                factura.FechaAutorizacion = autorizacion.FechaAutorizacion;
                factura.XmlAutorizado = autorizacion.XmlAutorizado;
                factura.MensajeSri = autorizacion.Mensaje;
                factura.EstadoSri = autorizacion.Estado == "AUTORIZADO"
                    ? EstadoFacturaSri.Autorizada
                    : EstadoFacturaSri.NoAutorizada;
            }

            if (factura.EstadoSri == EstadoFacturaSri.Autorizada)
            {
                await subscriptionService.IncrementarConsumoAsync(empresa.Id, fecha, cancellationToken);
                empresa.SecuencialActual++;

                if (request.EnviarCorreo && !string.IsNullOrWhiteSpace(cliente.Email))
                {
                    var pdf = facturaPdfService.Generar(factura);
                    await emailService.EnviarFacturaAsync(
                        cliente.Email,
                        pdf,
                        factura.XmlAutorizado ?? factura.XmlFirmado ?? factura.XmlGenerado,
                        cancellationToken);
                }
            }

            await context.SaveChangesAsync(cancellationToken);

            return Ok(new FacturaEmitidaResponse(
                factura.Id,
                factura.Numero,
                factura.ClaveAcceso,
                factura.EstadoSri.ToString(),
                factura.NumeroAutorizacion,
                factura.FechaAutorizacion,
                factura.MensajeSri));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id:guid}/pdf")]
    public async Task<IActionResult> DescargarPdf(Guid id, CancellationToken cancellationToken)
    {
        var factura = await context.Facturas
            .Include(f => f.Empresa)
            .Include(f => f.Cliente)
            .Include(f => f.Detalles)
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

        if (factura is null)
        {
            return NotFound();
        }

        var pdf = facturaPdfService.Generar(factura);
        return File(pdf, "application/pdf", $"factura-{factura.Numero}.pdf");
    }
}
