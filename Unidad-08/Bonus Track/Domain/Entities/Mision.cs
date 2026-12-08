namespace Domain.Entities
{
    public class Mision
    {
        public int IdMision { get; }
        public string TituloMision { get; set; }
        public string DetallesMision { get; set; }
        public int RecompensaMision { get; set; }

        public Mision(int idMision, string tituloMision, string detallesMision, int recompensaMision)
        {
            IdMision = idMision;
            TituloMision = tituloMision;
            DetallesMision = detallesMision;
            RecompensaMision = recompensaMision;
        }
    }
}
