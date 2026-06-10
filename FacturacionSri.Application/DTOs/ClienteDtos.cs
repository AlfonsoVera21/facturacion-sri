namespace FacturacionSri.DTOs;

public record CrearClienteDto(
    Guid EmpresaId,
    string TipoIdentificacion,
    string Identificacion,
    string RazonSocial,
    string? Email,
    string? Direccion);
