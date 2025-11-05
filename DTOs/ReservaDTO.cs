namespace Turismo.API.DTOs;

public class ReservaListDTO
{
    public int IdReserva { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public string Destino { get; set; } = string.Empty;
    public DateOnly FechaSolicitud { get; set; }
    public DateOnly FechaCheckin { get; set; }
    public DateOnly FechaCheckout { get; set; }
    public int IdEstadoReserva { get; set; }
}

public class ReservaCreateDTO
{
    public int IdCliente { get; set; }
    public int IdAlojamiento { get; set; }
    public DateOnly FechaCheckin { get; set; }
    public DateOnly FechaCheckout { get; set; }
    public int? IdPaquete { get; set; }
    public int? IdPromocion { get; set; }
}
