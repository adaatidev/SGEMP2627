using Domain.Entities;

namespace Application.DTOs
{
    public class RegistroChicasMagicasDTO
    {
        public List<Distrito> ListadoDistritos { get; set; } = new List<Distrito>();
        public int? IdDistritoSeleccionado { get; set; }
        public List<ChicaMagica>? ListadoChicasPorDistrito { get; set; }

        public int? IdDistritoNuevo { get; set; }
        public string? NombreChicaNueva { get; set; }
        public string? ArmaMagicaNueva { get; set; }
        public int? NivelCorrupcionNuevo { get; set; }

        public string? Mensaje { get; set; }
        public bool EsError { get; set; }
    }
}
