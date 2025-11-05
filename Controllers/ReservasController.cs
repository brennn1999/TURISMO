using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turismo.API.DTOs;
using Turismo.API.Data.Models;
using Turismo.API.Services.Interfaces;

namespace Turismo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservasController : ControllerBase
{
    private readonly IReservaService _service;
    public ReservasController(IReservaService service) => _service = service;

    // GET /api/reservas?cliente=...&likeDestino=...&estadoIds=1,3&desde=2025-11-01&hasta=2025-11-30
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservaListDTO>>> Get(
        [FromQuery] string? cliente,
        [FromQuery] string? likeDestino,
        [FromQuery] string? estadoIds,
        [FromQuery] DateOnly? desde,
        [FromQuery] DateOnly? hasta)
    {
        var q = _service.Query()
            .Include(r => r.IdClienteNavigation)
            .Include(r => r.IdAlojamientoNavigation)
                .ThenInclude(a => a.IdDestinoNavigation)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(cliente))
            q = q.Where(r => (r.IdClienteNavigation.Nombre + " " + r.IdClienteNavigation.Apellido)
                             .Contains(cliente));
        if (!string.IsNullOrWhiteSpace(likeDestino))
            q = q.Where(r => r.IdAlojamientoNavigation.IdDestinoNavigation.Nombre.Contains(likeDestino));

        if (!string.IsNullOrWhiteSpace(estadoIds))
        {
            var ids = estadoIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
                               .Select(int.Parse).ToList();
            q = q.Where(r => ids.Contains(r.IdEstadoReserva));
        }

        if (desde.HasValue) q = q.Where(r => r.FechaSolicitud >= desde.Value);
        if (hasta.HasValue) q = q.Where(r => r.FechaSolicitud <= hasta.Value);

        var data = await q.OrderByDescending(r => r.FechaSolicitud)
            .Select(r => new ReservaListDTO
            {
                IdReserva = r.IdReserva,
                Cliente = r.IdClienteNavigation.Nombre + " " + r.IdClienteNavigation.Apellido,
                Destino = r.IdAlojamientoNavigation.IdDestinoNavigation.Nombre,
                FechaSolicitud = r.FechaSolicitud,
                FechaCheckin = r.FechaCheckin,
                FechaCheckout = r.FechaCheckout,
                IdEstadoReserva = r.IdEstadoReserva
            })
            .ToListAsync();

        return Ok(data);
    }

    // GET /api/reservas/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var r = await _service.Query()
            .Include(x => x.IdClienteNavigation)
            .Include(x => x.IdAlojamientoNavigation).ThenInclude(a => a.IdDestinoNavigation)
            .FirstOrDefaultAsync(x => x.IdReserva == id);

        return r is null ? NotFound() : Ok(r);
    }

    // POST /api/reservas
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] ReservaCreateDTO dto)
    {
        var r = new Reserva
        {
            IdCliente = dto.IdCliente,
            IdAlojamiento = dto.IdAlojamiento,
            FechaCheckin = dto.FechaCheckin,
            FechaCheckout = dto.FechaCheckout,
            IdPaquete = dto.IdPaquete,
            IdPromocion = dto.IdPromocion,
            IdEstadoReserva = 1 // Pendiente (ajustá al id real de tu catálogo)
        };

        var id = await _service.CrearAsync(r);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    // PUT /api/reservas/5/estado/3   (cambia estado vía SP)
    [HttpPut("{id:int}/estado/{idEstado:int}")]
    public async Task<IActionResult> PutEstado(int id, int idEstado)
    {
        await _service.CambiarEstadoAsync(id, idEstado);
        return NoContent();
    }

    // (Opcional) PUT completo
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] Reserva entity)
    {
        if (id != entity.IdReserva) return BadRequest("Id del path y del body no coinciden.");
        await _service.ActualizarAsync(entity);
        return NoContent();
    }

    // (Opcional) DELETE
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.EliminarAsync(id);
        return NoContent();
    }
}
