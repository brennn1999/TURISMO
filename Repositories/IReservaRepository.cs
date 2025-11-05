using Turismo.API.Data.Models;

namespace Turismo.API.Repositories.Interfaces;

public interface IReservaRepository
{
    IQueryable<Reserva> Query();                 // para filtros
    Task<Reserva?> GetByIdAsync(int id);
    Task AddAsync(Reserva r);
    Task UpdateAsync(Reserva r);
    Task DeleteAsync(int id);
    Task<int> SaveAsync();
}
