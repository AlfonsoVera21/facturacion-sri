using System.Globalization;
using System.Xml.Linq;
using FacturacionSri.Domain.Entities;

namespace FacturacionSri.Sri.Xml;

public class FacturaXmlGenerator
{
    public XDocument Generar(Empresa empresa, Cliente cliente, Factura factura)
    {
        return new XDocument(
            new XDeclaration("1.0", "UTF-8", null),
            new XElement("factura",
                new XAttribute("id", "comprobante"),
                new XAttribute("version", "1.1.0"),
                CrearInfoTributaria(empresa, factura),
                CrearInfoFactura(empresa, cliente, factura),
                CrearDetalles(factura)));
    }

    private static XElement CrearInfoTributaria(Empresa empresa, Factura factura)
    {
        return new XElement("infoTributaria",
            El("ambiente", ((int)empresa.Ambiente).ToString(CultureInfo.InvariantCulture)),
            El("tipoEmision", "1"),
            El("razonSocial", empresa.RazonSocial),
            El("nombreComercial", empresa.NombreComercial ?? empresa.RazonSocial),
            El("ruc", empresa.Ruc),
            El("claveAcceso", factura.ClaveAcceso),
            El("codDoc", "01"),
            El("estab", empresa.CodigoEstablecimiento),
            El("ptoEmi", empresa.PuntoEmision),
            El("secuencial", factura.Numero[^9..]),
            El("dirMatriz", empresa.DireccionMatriz));
    }

    private static XElement CrearInfoFactura(Empresa empresa, Cliente cliente, Factura factura)
    {
        return new XElement("infoFactura",
            El("fechaEmision", factura.FechaEmision.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
            El("dirEstablecimiento", empresa.DireccionMatriz),
            El("obligadoContabilidad", "NO"),
            El("tipoIdentificacionComprador", cliente.TipoIdentificacion),
            El("razonSocialComprador", cliente.RazonSocial),
            El("identificacionComprador", cliente.Identificacion),
            El("direccionComprador", cliente.Direccion ?? "CONSUMIDOR FINAL"),
            El("totalSinImpuestos", Money(factura.SubtotalSinImpuestos)),
            El("totalDescuento", Money(factura.Detalles.Sum(d => d.Descuento))),
            new XElement("totalConImpuestos",
                new XElement("totalImpuesto",
                    El("codigo", "2"),
                    El("codigoPorcentaje", CodigoPorcentajeIva(factura.Detalles.FirstOrDefault()?.PorcentajeIva ?? 0m)),
                    El("baseImponible", Money(factura.SubtotalSinImpuestos)),
                    El("valor", Money(factura.Iva)))),
            El("propina", "0.00"),
            El("importeTotal", Money(factura.Total)),
            El("moneda", "DOLAR"),
            new XElement("pagos",
                new XElement("pago",
                    El("formaPago", "20"),
                    El("total", Money(factura.Total)),
                    El("plazo", "0"),
                    El("unidadTiempo", "dias"))));
    }

    private static XElement CrearDetalles(Factura factura)
    {
        return new XElement("detalles",
            factura.Detalles.Select(detalle =>
                new XElement("detalle",
                    El("codigoPrincipal", detalle.Codigo),
                    El("descripcion", detalle.Descripcion),
                    El("cantidad", Qty(detalle.Cantidad)),
                    El("precioUnitario", Qty(detalle.PrecioUnitario)),
                    El("descuento", Money(detalle.Descuento)),
                    El("precioTotalSinImpuesto", Money(detalle.Subtotal)),
                    new XElement("impuestos",
                        new XElement("impuesto",
                            El("codigo", "2"),
                            El("codigoPorcentaje", CodigoPorcentajeIva(detalle.PorcentajeIva)),
                            El("tarifa", Qty(detalle.PorcentajeIva)),
                            El("baseImponible", Money(detalle.Subtotal)),
                            El("valor", Money(detalle.ValorIva)))))));
    }

    private static XElement El(string name, string value) => new(name, value);
    private static string Money(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
    private static string Qty(decimal value) => value.ToString("0.######", CultureInfo.InvariantCulture);

    private static string CodigoPorcentajeIva(decimal porcentaje) => porcentaje switch
    {
        0 => "0",
        12 => "2",
        14 => "3",
        15 => "4",
        _ => "2"
    };
}
