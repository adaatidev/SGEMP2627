using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities {
    public class Mision {
        public int IdMision { get; }
        public string NombreMision { get; set; }
        public string DetallesMision { get; set; }
        public int RecompensaMision { get; set; }

        public Mision(int idMision, string nombreMision, string detallesMision, int recompensaMision) {
            IdMision = idMision;
            NombreMision = nombreMision;
            DetallesMision = detallesMision;
            RecompensaMision = recompensaMision;
        }
    }

}
