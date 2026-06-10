namespace FacturacionSri.Domain.Entities;

public class Producto
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public Empresa Empresa { get; set; } = null!;
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public decimal PrecioUnitario { get; set; }
    public decimal PorcentajeIva { get; set; } = 15m;
    public bool Activo { get; set; } = true;
}
