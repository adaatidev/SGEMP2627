using Domain.Entities;

namespace Application.DTOs
{
    public class TallerSantaDTO
    {
        public List<Carta> ListadoCartas { get; }
        public int? IdCartaSeleccionada { get; set; }
        public Carta? CartaSeleccionada { get; set; }
        public string? RegaloCambiado { get; set; }
        public string? EstadoCambiado { get; set; }
        public string? NuevoNombre { get; set; }
        public string? NuevaCiudad { get; set; }
        public string? NuevoRegalo { get; set; }
        public string? Mensaje { get; set; }
        public bool EsError { get; set; }

        public TallerSantaDTO(
            List<Carta> listadoCartas,
            Carta? cartaSeleccionada = null,
            string? mensaje = null,
            bool esError = false)
        {
            ListadoCartas = listadoCartas;
            CartaSeleccionada = cartaSeleccionada;
            Mensaje = mensaje;
            EsError = esError;

            if (cartaSeleccionada != null)
            {
                IdCartaSeleccionada = cartaSeleccionada.IdCarta;
                RegaloCambiado = cartaSeleccionada.RegaloPedido;
                EstadoCambiado = cartaSeleccionada.Estado;
            }
        }
    }
}