using FacturacionSri.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FacturacionSri.Infrastructure.Persistence.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("Productos");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Codigo).HasMaxLength(50).IsRequired();
        builder.Property(p => p.Nombre).HasMaxLength(300).IsRequired();
        builder.Property(p => p.PrecioUnitario).HasPrecision(18, 6);
        builder.Property(p => p.PorcentajeIva).HasPrecision(5, 2);
        builder.HasIndex(p => new { p.EmpresaId, p.Codigo }).IsUnique();
    }
}
