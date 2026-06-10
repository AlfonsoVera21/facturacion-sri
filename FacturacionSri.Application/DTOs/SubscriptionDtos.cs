namespace FacturacionSri.DTOs;

public record CrearSuscripcionDto(
    Guid EmpresaId,
    Guid PlanId,
    DateTime FechaInicio,
    DateTime FechaFin,
    string? ReferenciaPago);

public record SubscriptionStatusDto(
    Guid EmpresaId,
    string Plan,
    bool Activa,
    DateTime FechaFin,
    int FacturasUsadas,
    int MaxFacturasMensuales);
