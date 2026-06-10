using FacturacionSri.Domain.Enums;

namespace FacturacionSri.DTOs;

public record CrearEmpresaDto(
    string Ruc,
    string RazonSocial,
    string? NombreComercial,
    string DireccionMatriz,
    string CodigoEstablecimiento,
    string PuntoEmision,
    AmbienteSri Ambiente,
    string? CertificadoRuta,
    string? CertificadoPasswordProtegida);

public record EmpresaResponseDto(
    Guid Id,
    string Ruc,
    string RazonSocial,
    string? NombreComercial,
    string CodigoEstablecimiento,
    string PuntoEmision,
    int SecuencialActual,
    AmbienteSri Ambiente,
    bool Activa);
