using FacturacionSri.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FacturacionSri.Infrastructure.Persistence.Configurations;

public class SuscripcionConfiguration : IEntityTypeConfiguration<Suscripcion>
{
    public void Configure(EntityTypeBuilder<Suscripcion> builder)
    {
        builder.ToTable("Suscripciones");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.ReferenciaPago).HasMaxLength(120);
        builder.HasOne(s => s.Plan)
            .WithMany(p => p.Suscripciones)
            .HasForeignKey(s => s.PlanId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(s => new { s.EmpresaId, s.Activa });
    }
}
