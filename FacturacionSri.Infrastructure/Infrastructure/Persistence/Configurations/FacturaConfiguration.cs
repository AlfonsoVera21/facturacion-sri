using FacturacionSri.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FacturacionSri.Infrastructure.Persistence.Configurations;

public class FacturaConfiguration : IEntityTypeConfiguration<Factura>
{
    public void Configure(EntityTypeBuilder<Factura> builder)
    {
        builder.ToTable("Facturas");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Numero).HasMaxLength(17).IsRequired();
        builder.Property(f => f.ClaveAcceso).HasMaxLength(49).IsRequired();
        builder.Property(f => f.SubtotalSinImpuestos).HasPrecision(18, 2);
        builder.Property(f => f.Iva).HasPrecision(18, 2);
        builder.Property(f => f.Total).HasPrecision(18, 2);
        builder.Property(f => f.NumeroAutorizacion).HasMaxLength(60);
        builder.Property(f => f.MensajeSri).HasMaxLength(2000);
        builder.Property(f => f.XmlGenerado).HasColumnType("xml");
        builder.Property(f => f.XmlFirmado).HasColumnType("xml");
        builder.Property(f => f.XmlAutorizado).HasColumnType("xml");
        builder.HasIndex(f => new { f.EmpresaId, f.Numero }).IsUnique();
        builder.HasIndex(f => f.ClaveAcceso).IsUnique();
        builder.HasOne(f => f.Empresa)
            .WithMany(e => e.Facturas)
            .HasForeignKey(f => f.EmpresaId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(f => f.Cliente)
            .WithMany()
            .HasForeignKey(f => f.ClienteId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasMany(f => f.Detalles)
            .WithOne(d => d.Factura)
            .HasForeignKey(d => d.FacturaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
