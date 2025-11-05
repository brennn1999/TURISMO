
using Turismo.API.Data.Models;

namespace Turismo.API.Services.Interfaces;

public interface IReservaService
{
    IQueryable<Reserva> Query();
    Task<int> CrearAsync(Reserva r);
    Task CambiarEstadoAsync(int idReserva, int idEstadoReserva);

    // opcionales
    Task ActualizarAsync(Reserva r);
    Task EliminarAsync(int id);
    
}
