using FacturacionSri.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FacturacionSri.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Factura> Facturas => Set<Factura>();
    public DbSet<FacturaDetalle> FacturaDetalles => Set<FacturaDetalle>();
    public DbSet<Plan> Planes => Set<Plan>();
    public DbSet<Suscripcion> Suscripciones => Set<Suscripcion>();
    public DbSet<ConsumoMensual> ConsumosMensuales => Set<ConsumoMensual>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        SeedPlanes(modelBuilder);
    }

    private static void SeedPlanes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Plan>().HasData(
            new Plan
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Nombre = "Basico",
                PrecioMensual = 10m,
                MaxFacturasMensuales = 100,
                Activo = true
            },
            new Plan
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Nombre = "Pro",
                PrecioMensual = 20m,
                MaxFacturasMensuales = 500,
                Activo = true
            },
            new Plan
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Nombre = "Ilimitado",
                PrecioMensual = 40m,
                MaxFacturasMensuales = 0,
                Activo = true
            });
    }
}
