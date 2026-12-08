using Domain.Entities;

namespace Application.DTOs
{
    public class ListaMisionesConMisionSeleccionadaDTO
    {
        public List<Mision> ListadoMisiones { get; }
        public Mision? MisionSeleccionada { get; }
        public bool EsDescanso { get; }

        public ListaMisionesConMisionSeleccionadaDTO(List<Mision> listadoMisiones, Mision? misionSeleccionada, bool esDescanso)
        {
            ListadoMisiones = listadoMisiones;
            MisionSeleccionada = misionSeleccionada;
            EsDescanso = esDescanso;
        }

        public ListaMisionesConMisionSeleccionadaDTO(List<Mision> listadoMisiones, bool esDescanso)
        {
            ListadoMisiones = listadoMisiones;
            MisionSeleccionada = null;
            EsDescanso = esDescanso;
        }
    }
}
