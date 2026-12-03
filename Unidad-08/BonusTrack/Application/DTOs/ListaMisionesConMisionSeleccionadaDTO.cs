using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Application.DTOs {
    public class ListaMisionesConMisionSeleccionadaDTO {
        public List<Mision> ListaMisiones { get; }
        public Mision? MisionSeleccionada { get; }
        public bool EsDescanso { get; }

        public ListaMisionesConMisionSeleccionadaDTO (Mision? misionSeleccionada, List<Mision> listaMisiones, bool esDescanso) {
            MisionSeleccionada = misionSeleccionada;
            ListaMisiones = listaMisiones;
            EsDescanso = esDescanso;
        }
        
        public ListaMisionesConMisionSeleccionadaDTO (List<Mision> listaMisiones, bool esDescanso) {
            MisionSeleccionada = null;
            ListaMisiones = listaMisiones;
            EsDescanso = esDescanso;
        }
    }
}
