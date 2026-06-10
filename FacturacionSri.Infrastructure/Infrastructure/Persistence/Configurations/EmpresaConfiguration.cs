using FacturacionSri.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FacturacionSri.Infrastructure.Persistence.Configurations;

public class EmpresaConfiguration : IEntityTypeConfiguration<Empresa>
{
    public void Configure(EntityTypeBuilder<Empresa> builder)
    {
        builder.ToTable("Empresas");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Ruc).HasMaxLength(13).IsRequired();
        builder.Property(e => e.RazonSocial).HasMaxLength(300).IsRequired();
        builder.Property(e => e.NombreComercial).HasMaxLength(300);
        builder.Property(e => e.DireccionMatriz).HasMaxLength(300).IsRequired();
        builder.Property(e => e.CodigoEstablecimiento).HasMaxLength(3).IsRequired();
        builder.Property(e => e.PuntoEmision).HasMaxLength(3).IsRequired();
        builder.Property(e => e.CertificadoRuta).HasMaxLength(500);
        builder.Property(e => e.CertificadoPasswordProtegida).HasMaxLength(1000);
        builder.HasIndex(e => e.Ruc).IsUnique();
    }
}
