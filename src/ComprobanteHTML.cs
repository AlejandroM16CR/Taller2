
namespace SalaEventos;

public class ComprobanteHTML : IFormatoComprobante
{
    public string Extension => ".html";

    public string GenerarComprobante(Reserva reserva, Sala sala, Cliente cliente)
    {
        return "<div class='comprobante'><h1>Reserva #" + reserva.Id + "</h1>" +
               "<p>Cliente: " + cliente.Nombre + "</p>" +
               "<p>Sala: " + sala.Nombre + "</p>" +
               "<p>Fecha: " + reserva.Fecha.ToString("dd/MM/yyyy") + "</p>" +
               "<p>Total: " + reserva.Total + "</p></div>"
               ;
    }
}
