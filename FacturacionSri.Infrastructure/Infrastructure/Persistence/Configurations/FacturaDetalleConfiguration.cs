using FacturacionSri.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FacturacionSri.Infrastructure.Persistence.Configurations;

public class FacturaDetalleConfiguration : IEntityTypeConfiguration<FacturaDetalle>
{
    public void Configure(EntityTypeBuilder<FacturaDetalle> builder)
    {
        builder.ToTable("FacturaDetalles");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Codigo).HasMaxLength(50).IsRequired();
        builder.Property(d => d.Descripcion).HasMaxLength(300).IsRequired();
        builder.Property(d => d.Cantidad).HasPrecision(18, 6);
        builder.Property(d => d.PrecioUnitario).HasPrecision(18, 6);
        builder.Property(d => d.Descuento).HasPrecision(18, 2);
        builder.Property(d => d.PorcentajeIva).HasPrecision(5, 2);
        builder.Property(d => d.Subtotal).HasPrecision(18, 2);
        builder.Property(d => d.ValorIva).HasPrecision(18, 2);
        builder.Property(d => d.Total).HasPrecision(18, 2);
    }
}
