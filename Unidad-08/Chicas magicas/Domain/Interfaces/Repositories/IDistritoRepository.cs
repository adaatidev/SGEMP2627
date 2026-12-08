using Domain.Entities;

namespace Domain.Interfaces.Repositories
{
    public interface IDistritoRepository
    {
        public List<Distrito> GetAllDistritos();
        public Distrito? GetDistritoById(int idDistrito);
    }
}
