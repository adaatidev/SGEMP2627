namespace Domain.Entities
{
    public class Distrito
    {
        public int IdDistrito { get; }
        public string NombreDistrito { get; set; }
        public int CapacidadMaxima { get; set; }

        public Distrito(int idDistrito, string nombreDistrito, int capacidadMaxima)
        {
            IdDistrito = idDistrito;
            NombreDistrito = nombreDistrito;
            CapacidadMaxima = capacidadMaxima;
        }
    }
}
