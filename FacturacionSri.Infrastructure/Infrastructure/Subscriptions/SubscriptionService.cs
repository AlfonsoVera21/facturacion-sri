using FacturacionSri.Domain.Entities;
using FacturacionSri.Application.Abstractions.Subscriptions;
using FacturacionSri.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FacturacionSri.Infrastructure.Subscriptions;

public class SubscriptionService(AppDbContext context) : ISubscriptionService
{
    public async Task ValidarPuedeFacturarAsync(Guid empresaId, DateTime fecha, CancellationToken cancellationToken = default)
    {
        var suscripcion = await context.Suscripciones
            .Include(s => s.Plan)
            .Where(s => s.EmpresaId == empresaId && s.Activa)
            .OrderByDescending(s => s.FechaFin)
            .FirstOrDefaultAsync(cancellationToken);

        if (suscripcion is null || suscripcion.FechaFin.Date < fecha.Date)
        {
            throw new InvalidOperationException("Suscripcion inactiva o vencida.");
        }

        var consumo = await ObtenerOCrearConsumoAsync(empresaId, fecha, cancellationToken);
        if (suscripcion.Plan.MaxFacturasMensuales > 0 &&
            consumo.FacturasEmitidas >= suscripcion.Plan.MaxFacturasMensuales)
        {
            throw new InvalidOperationException("Limite mensual de facturas alcanzado.");
        }
    }

    public async Task IncrementarConsumoAsync(Guid empresaId, DateTime fecha, CancellationToken cancellationToken = default)
    {
        var consumo = await ObtenerOCrearConsumoAsync(empresaId, fecha, cancellationToken);
        consumo.FacturasEmitidas++;
        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<ConsumoMensual> ObtenerOCrearConsumoAsync(Guid empresaId, DateTime fecha, CancellationToken cancellationToken)
    {
        var consumo = await context.ConsumosMensuales
            .FirstOrDefaultAsync(c => c.EmpresaId == empresaId && c.Anio == fecha.Year && c.Mes == fecha.Month, cancellationToken);

        if (consumo is not null)
        {
            return consumo;
        }

        consumo = new ConsumoMensual
        {
            Id = Guid.NewGuid(),
            EmpresaId = empresaId,
            Anio = fecha.Year,
            Mes = fecha.Month,
            FacturasEmitidas = 0
        };

        context.ConsumosMensuales.Add(consumo);
        await context.SaveChangesAsync(cancellationToken);
        return consumo;
    }
}
