using FacturacionSri.Domain.Enums;

namespace FacturacionSri.Domain.Entities;

public class Factura
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    public Empresa Empresa { get; set; } = null!;
    public Guid ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public string Numero { get; set; } = null!;
    public string ClaveAcceso { get; set; } = null!;
    public DateTime FechaEmision { get; set; }
    public decimal SubtotalSinImpuestos { get; set; }
    public decimal Iva { get; set; }
    public decimal Total { get; set; }
    public EstadoFacturaSri EstadoSri { get; set; } = EstadoFacturaSri.Pendiente;
    public string? NumeroAutorizacion { get; set; }
    public DateTime? FechaAutorizacion { get; set; }
    public string? MensajeSri { get; set; }
    public string? XmlGenerado { get; set; }
    public string? XmlFirmado { get; set; }
    public string? XmlAutorizado { get; set; }

    public ICollection<FacturaDetalle> Detalles { get; set; } = new List<FacturaDetalle>();
}
