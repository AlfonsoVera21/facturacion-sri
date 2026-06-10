using FacturacionSri.Domain.Entities;
using FacturacionSri.DTOs;
using FacturacionSri.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FacturacionSri.Controllers;

[ApiController]
[Route("api/clientes")]
public class ClientesController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] Guid empresaId, CancellationToken cancellationToken)
    {
        var clientes = await context.Clientes
            .Where(c => c.EmpresaId == empresaId)
            .OrderBy(c => c.RazonSocial)
            .ToListAsync(cancellationToken);

        return Ok(clientes);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CrearClienteDto dto, CancellationToken cancellationToken)
    {
        if (!await context.Empresas.AnyAsync(e => e.Id == dto.EmpresaId, cancellationToken))
        {
            return BadRequest("La empresa no existe.");
        }

        var cliente = new Cliente
        {
            Id = Guid.NewGuid(),
            EmpresaId = dto.EmpresaId,
            TipoIdentificacion = dto.TipoIdentificacion,
            Identificacion = dto.Identificacion,
            RazonSocial = dto.RazonSocial,
            Email = dto.Email,
            Direccion = dto.Direccion
        };

        context.Clientes.Add(cliente);
        await context.SaveChangesAsync(cancellationToken);
        return Ok(cliente);
    }
}
