namespace FacturacionSri.DTOs;

public record CrearProductoDto(
    Guid EmpresaId,
    string Codigo,
    string Nombre,
    decimal PrecioUnitario,
    decimal PorcentajeIva);
