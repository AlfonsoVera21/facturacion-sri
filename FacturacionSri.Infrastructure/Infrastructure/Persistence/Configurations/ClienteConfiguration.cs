using FacturacionSri.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FacturacionSri.Infrastructure.Persistence.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.TipoIdentificacion).HasMaxLength(2).IsRequired();
        builder.Property(c => c.Identificacion).HasMaxLength(20).IsRequired();
        builder.Property(c => c.RazonSocial).HasMaxLength(300).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(150);
        builder.Property(c => c.Direccion).HasMaxLength(300);
        builder.HasIndex(c => new { c.EmpresaId, c.Identificacion }).IsUnique();
    }
}
