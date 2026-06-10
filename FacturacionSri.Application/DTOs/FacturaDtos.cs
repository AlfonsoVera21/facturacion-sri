namespace FacturacionSri.DTOs;

public record EmitirFacturaRequest(
    Guid EmpresaId,
    Guid ClienteId,
    List<EmitirFacturaDetalleRequest> Detalles,
    bool EnviarCorreo = true);

public record EmitirFacturaDetalleRequest(
    Guid? ProductoId,
    string? Codigo,
    string? Descripcion,
    decimal Cantidad,
    decimal PrecioUnitario,
    decimal Descuento,
    decimal PorcentajeIva);

public record FacturaEmitidaResponse(
    Guid FacturaId,
    string Numero,
    string ClaveAcceso,
    string Estado,
    string? NumeroAutorizacion,
    DateTime? FechaAutorizacion,
    string? MensajeSri);
