using Domain.Entities;

namespace Domain.Interfaces.Repositories
{
    public interface IMisionRepository
    {
        public List<Mision> GetAllMisiones();
        public Mision? GetMisionById(int idMision);
    }
}
