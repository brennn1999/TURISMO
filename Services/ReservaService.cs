using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Turismo.API.Data;
using Turismo.API.Data.Models;
using Turismo.API.Repositories.Interfaces;
using Turismo.API.Services.Interfaces;

namespace Turismo.API.Services.Implementations;

public class ReservaService : IReservaService
{
    private readonly TurismoContext _context;
    private readonly IReservaRepository _repo;

    public ReservaService(TurismoContext context, IReservaRepository repo)
    {
        _context = context;
        _repo = repo;
    }

    public IQueryable<Reserva> Query() => _repo.Query();

    public async Task<int> CrearAsync(Reserva r)
    {
        // Validaciones básicas
        if (r.FechaCheckin > r.FechaCheckout)
            throw new InvalidOperationException("El check-in no puede ser posterior al check-out.");

        var alojamiento = await _context.Alojamientos.FindAsync(r.IdAlojamiento);
        if (alojamiento is null)
            throw new InvalidOperationException("Alojamiento inexistente.");
        if (alojamiento.Disponibilidad == false)
            throw new InvalidOperationException("Alojamiento no disponible.");

        // Seteos por defecto
        r.FechaSolicitud = DateOnly.FromDateTime(DateTime.Now);
        if (r.IdEstadoReserva == 0) r.IdEstadoReserva = 1; // 1 = Pendiente (ajustar si tu catálogo usa otro id)

        await _repo.AddAsync(r);
        await _repo.SaveAsync();
        return r.IdReserva;
    }

    /// <summary>
    /// Cambia el estado de la reserva ejecutando un Stored Procedure.
    /// Asegurate de que exista en la BD:  sp_ActualizarEstadoReserva(@IdReserva, @IdEstadoReserva)
    /// </summary>
    public async Task CambiarEstadoAsync(int idReserva, int idEstadoReserva)
    {
        var sql = "EXEC sp_ActualizarEstadoReserva @IdReserva, @IdEstadoReserva";
        var p1 = new SqlParameter("@IdReserva", idReserva);
        var p2 = new SqlParameter("@IdEstadoReserva", idEstadoReserva);
        await _context.Database.ExecuteSqlRawAsync(sql, p1, p2);
    }

    // (Opcional) update/delete simples por si después los necesitás
    public async Task ActualizarAsync(Reserva r)
    {
        // Podés sumar validaciones de negocio acá
        _context.Reservas.Update(r);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(int id)
    {
        var entity = await _context.Reservas.FindAsync(id);
        if (entity is null) return;
        _context.Reservas.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
