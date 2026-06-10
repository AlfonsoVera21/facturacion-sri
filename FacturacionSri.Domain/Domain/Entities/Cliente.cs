namespace FacturacionSri.Domain.Entities;

public class Cliente
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public Empresa Empresa { get; set; } = null!;
    public string TipoIdentificacion { get; set; } = null!;
    public string Identificacion { get; set; } = null!;
    public string RazonSocial { get; set; } = null!;
    public string? Email { get; set; }
    public string? Direccion { get; set; }
    public bool Activo { get; set; } = true;
}
