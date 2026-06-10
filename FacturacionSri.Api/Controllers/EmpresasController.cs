using FacturacionSri.Domain.Entities;
using FacturacionSri.DTOs;
using FacturacionSri.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FacturacionSri.Controllers;

[ApiController]
[Route("api/empresas")]
public class EmpresasController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var empresas = await context.Empresas
            .OrderBy(e => e.RazonSocial)
            .Select(e => new EmpresaResponseDto(
                e.Id,
                e.Ruc,
                e.RazonSocial,
                e.NombreComercial,
                e.CodigoEstablecimiento,
                e.PuntoEmision,
                e.SecuencialActual,
                e.Ambiente,
                e.Activa))
            .ToListAsync(cancellationToken);

        return Ok(empresas);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var empresa = await context.Empresas.FindAsync([id], cancellationToken);
        return empresa is null ? NotFound() : Ok(empresa);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CrearEmpresaDto dto, CancellationToken cancellationToken)
    {
        var empresa = new Empresa
        {
            Id = Guid.NewGuid(),
            Ruc = dto.Ruc,
            RazonSocial = dto.RazonSocial,
            NombreComercial = dto.NombreComercial,
            DireccionMatriz = dto.DireccionMatriz,
            CodigoEstablecimiento = dto.CodigoEstablecimiento,
            PuntoEmision = dto.PuntoEmision,
            Ambiente = dto.Ambiente,
            CertificadoRuta = dto.CertificadoRuta,
            CertificadoPasswordProtegida = dto.CertificadoPasswordProtegida
        };

        context.Empresas.Add(empresa);
        await context.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = empresa.Id }, empresa);
    }
}
