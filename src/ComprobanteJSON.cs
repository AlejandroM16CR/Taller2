
namespace SalaEventos;

public class ComprobanteJSON : IFormatoComprobante
{
    public string Extension => ".json";

    public string GenerarComprobante(Reserva reserva, Sala sala, Cliente cliente)
    {
        return "{\"id\":" + reserva.Id +
               ",\"cliente\":\"" + cliente.Nombre +
               "\",\"sala\":\"" + sala.Nombre +
               "\",\"total\":" + reserva.Total + "}";
    }
}
