using Microsoft.EntityFrameworkCore;
using Turismo.API.Data;
using Turismo.API.Data.Models;
using Turismo.API.Repositories.Interfaces;

namespace Turismo.API.Repositories.Implementations;

public class ReservaRepository : IReservaRepository
{
    private readonly TurismoContext _context;

    public ReservaRepository(TurismoContext context)
    {
        _context = context;
    }

    public IQueryable<Reserva> Query() =>
        _context.Reservas
            .Include(r => r.IdClienteNavigation)
            .Include(r => r.IdAlojamientoNavigation)
                .ThenInclude(a => a.IdDestinoNavigation)
            .AsQueryable();

    public async Task<Reserva?> GetByIdAsync(int id)
    {
        return await Query().FirstOrDefaultAsync(r => r.IdReserva == id);
    }

    public async Task AddAsync(Reserva reserva)
    {
        await _context.Reservas.AddAsync(reserva);
    }

    public Task UpdateAsync(Reserva reserva)
    {
        _context.Reservas.Update(reserva);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Reservas.FindAsync(id);
        if (entity != null)
            _context.Reservas.Remove(entity);
    }

    public Task<int> SaveAsync()
    {
        return _context.SaveChangesAsync();
    }
}
