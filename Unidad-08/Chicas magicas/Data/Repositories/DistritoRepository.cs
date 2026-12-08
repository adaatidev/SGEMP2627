using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Data.Repositories
{
    public class DistritoRepository : IDistritoRepository
    {
        private readonly List<Distrito> _distritos = new List<Distrito>
        {
            new Distrito(1, "Distrito Central", 3),
            new Distrito(2, "Barrio Portuario", 2),
            new Distrito(3, "Zona Residencial Norte", 3),
        };

        public List<Distrito> GetAllDistritos()
        {
            return _distritos;
        }
        public Distrito? GetDistritoById(int idDistrito)
        {
            return _distritos.FirstOrDefault(distrito => distrito.IdDistrito == idDistrito);
        }
    }
}
