namespace Domain.Entities
{
    public class ChicaMagica
    {
        public int IdChica { get; set; }
        public string NombreChica { get; set; }
        public string ArmaMagica { get; set; }
        public int NivelCorrupcion { get; set; }
        public string Estado { get; set; }
        public int IdDistrito { get; set; }

        public ChicaMagica(int idChica, string nombreChica, string armaMagica, int nivelCorrupcion, string estado, int idDistrito)
        {
            IdChica = idChica;
            NombreChica = nombreChica;
            ArmaMagica = armaMagica;
            NivelCorrupcion = nivelCorrupcion;
            Estado = estado;
            IdDistrito = idDistrito;
        }
    }
}
