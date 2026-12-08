using Domain.Entities;

namespace Domain.Interfaces.Repositories
{
    public interface IChicaMagicaRepository
    {
        public List<ChicaMagica> GetAllChicasMagicas();
        public List<ChicaMagica> GetChicasMagicasByDistritoId(int idDistrito);
        public void AnadirChicaMagica(ChicaMagica nuevaChicaMagica);
    }
}
