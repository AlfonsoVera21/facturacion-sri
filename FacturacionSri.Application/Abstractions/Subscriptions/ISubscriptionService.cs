namespace FacturacionSri.Application.Abstractions.Subscriptions;

public interface ISubscriptionService
{
    Task ValidarPuedeFacturarAsync(Guid empresaId, DateTime fecha, CancellationToken cancellationToken = default);
    Task IncrementarConsumoAsync(Guid empresaId, DateTime fecha, CancellationToken cancellationToken = default);
}
