using FacturacionSri.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FacturacionSri.Infrastructure.Persistence.Configurations;

public class ConsumoMensualConfiguration : IEntityTypeConfiguration<ConsumoMensual>
{
    public void Configure(EntityTypeBuilder<ConsumoMensual> builder)
    {
        builder.ToTable("ConsumosMensuales");
        builder.HasKey(c => c.Id);
        builder.HasIndex(c => new { c.EmpresaId, c.Anio, c.Mes }).IsUnique();
    }
}
