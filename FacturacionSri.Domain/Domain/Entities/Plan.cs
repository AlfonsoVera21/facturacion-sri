namespace FacturacionSri.Domain.Entities;

public class Plan
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = null!;
    public decimal PrecioMensual { get; set; }
    public int MaxFacturasMensuales { get; set; }
    public bool Activo { get; set; } = true;
    public ICollection<Suscripcion> Suscripciones { get; set; } = new List<Suscripcion>();
}
