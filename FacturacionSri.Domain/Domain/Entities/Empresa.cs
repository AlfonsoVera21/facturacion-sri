using FacturacionSri.Domain.Enums;

namespace FacturacionSri.Domain.Entities;

public class Empresa
{
    public Guid Id { get; set; }
    public string Ruc { get; set; } = null!;
    public string RazonSocial { get; set; } = null!;
    public string? NombreComercial { get; set; }
    public string DireccionMatriz { get; set; } = null!;
    public string CodigoEstablecimiento { get; set; } = "001";
    public string PuntoEmision { get; set; } = "001";
    public int SecuencialActual { get; set; } = 1;
    public AmbienteSri Ambiente { get; set; } = AmbienteSri.Pruebas;
    public string? CertificadoRuta { get; set; }
    public string? CertificadoPasswordProtegida { get; set; }
    public bool Activa { get; set; } = true;

    public ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    public ICollection<Factura> Facturas { get; set; } = new List<Factura>();
    public ICollection<Suscripcion> Suscripciones { get; set; } = new List<Suscripcion>();
    public ICollection<ConsumoMensual> ConsumosMensuales { get; set; } = new List<ConsumoMensual>();
}
