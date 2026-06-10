using FacturacionSri.Domain.Entities;
using FacturacionSri.DTOs;
using FacturacionSri.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FacturacionSri.Controllers;

[ApiController]
[Route("api/planes")]
public class PlanesController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
        => Ok(await context.Planes.Where(p => p.Activo).OrderBy(p => p.PrecioMensual).ToListAsync(cancellationToken));

    [HttpPost("suscripciones")]
    public async Task<IActionResult> CrearSuscripcion(CrearSuscripcionDto dto, CancellationToken cancellationToken)
    {
        if (!await context.Empresas.AnyAsync(e => e.Id == dto.EmpresaId, cancellationToken))
        {
            return BadRequest("La empresa no existe.");
        }

        if (!await context.Planes.AnyAsync(p => p.Id == dto.PlanId && p.Activo, cancellationToken))
        {
            return BadRequest("El plan no existe o esta inactivo.");
        }

        var activas = await context.Suscripciones
            .Where(s => s.EmpresaId == dto.EmpresaId && s.Activa)
            .ToListAsync(cancellationToken);

        foreach (var activa in activas)
        {
            activa.Activa = false;
        }

        var suscripcion = new Suscripcion
        {
            Id = Guid.NewGuid(),
            EmpresaId = dto.EmpresaId,
            PlanId = dto.PlanId,
            FechaInicio = dto.FechaInicio,
            FechaFin = dto.FechaFin,
            ReferenciaPago = dto.ReferenciaPago,
            Activa = true
        };

        context.Suscripciones.Add(suscripcion);
        await context.SaveChangesAsync(cancellationToken);
        return Ok(suscripcion);
    }

    [HttpGet("suscripciones/{empresaId:guid}/estado")]
    public async Task<IActionResult> Estado(Guid empresaId, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var suscripcion = await context.Suscripciones
            .Include(s => s.Plan)
            .Where(s => s.EmpresaId == empresaId && s.Activa)
            .OrderByDescending(s => s.FechaFin)
            .FirstOrDefaultAsync(cancellationToken);

        if (suscripcion is null)
        {
            return NotFound("La empresa no tiene suscripcion activa.");
        }

        var consumo = await context.ConsumosMensuales
            .FirstOrDefaultAsync(c => c.EmpresaId == empresaId && c.Anio == now.Year && c.Mes == now.Month, cancellationToken);

        return Ok(new SubscriptionStatusDto(
            empresaId,
            suscripcion.Plan.Nombre,
            suscripcion.Activa && suscripcion.FechaFin.Date >= now.Date,
            suscripcion.FechaFin,
            consumo?.FacturasEmitidas ?? 0,
            suscripcion.Plan.MaxFacturasMensuales));
    }
}
