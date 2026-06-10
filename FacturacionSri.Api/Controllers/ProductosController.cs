using FacturacionSri.Domain.Entities;
using FacturacionSri.DTOs;
using FacturacionSri.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FacturacionSri.Controllers;

[ApiController]
[Route("api/productos")]
public class ProductosController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] Guid empresaId, CancellationToken cancellationToken)
    {
        var productos = await context.Productos
            .Where(p => p.EmpresaId == empresaId)
            .OrderBy(p => p.Nombre)
            .ToListAsync(cancellationToken);

        return Ok(productos);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CrearProductoDto dto, CancellationToken cancellationToken)
    {
        if (!await context.Empresas.AnyAsync(e => e.Id == dto.EmpresaId, cancellationToken))
        {
            return BadRequest("La empresa no existe.");
        }

        var producto = new Producto
        {
            Id = Guid.NewGuid(),
            EmpresaId = dto.EmpresaId,
            Codigo = dto.Codigo,
            Nombre = dto.Nombre,
            PrecioUnitario = dto.PrecioUnitario,
            PorcentajeIva = dto.PorcentajeIva
        };

        context.Productos.Add(producto);
        await context.SaveChangesAsync(cancellationToken);
        return Ok(producto);
    }
}
