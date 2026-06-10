namespace FacturacionSri.DTOs;

public record SriRecepcionResult(string Estado, string? Mensaje);

public record SriAutorizacionResult(
    string? Estado,
    string? NumeroAutorizacion,
    DateTime? FechaAutorizacion,
    string? XmlAutorizado,
    string? Mensaje);
