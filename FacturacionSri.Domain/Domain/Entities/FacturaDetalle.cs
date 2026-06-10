namespace FacturacionSri.Domain.Entities;

public class FacturaDetalle
{
    public Guid Id { get; set; }
    public Guid FacturaId { get; set; }
    public Factura Factura { get; set; } = null!;
    public Guid? ProductoId { get; set; }
    public Producto? Producto { get; set; }
    public string Codigo { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Descuento { get; set; }
    public decimal PorcentajeIva { get; set; }
    public decimal Subtotal { get; set; }
    public decimal ValorIva { get; set; }
    public decimal Total { get; set; }
}
