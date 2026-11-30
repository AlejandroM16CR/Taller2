namespace SalaEventos;
public interface IFormatoComprobante
{
    string Extension { get; }
    string GenerarComprobante(Reserva reserva, Sala sala, Cliente cliente);
}