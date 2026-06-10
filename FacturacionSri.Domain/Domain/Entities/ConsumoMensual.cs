namespace FacturacionSri.Domain.Entities;

public class ConsumoMensual
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public Empresa Empresa { get; set; } = null!;
    public int Anio { get; set; }
    public int Mes { get; set; }
    public int FacturasEmitidas { get; set; }
}
