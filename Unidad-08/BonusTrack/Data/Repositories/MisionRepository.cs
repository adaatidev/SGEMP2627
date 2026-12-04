using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Data.Repositories
{
    public class MisionRepository : IMisionRepository
    {
        // Listado de misiones
        private List<Mision> _listadoMisionesMock = new List<Mision> {
            new Mision(1, "Misión 1", "Característica 1", 100),
            new Mision(2, "Misión 2", "Característica 2", 200),
            new Mision(3, "Misión 3", "Característica 3", 300),
            new Mision(4, "Misión 4", "Característica 4", 400),
            new Mision(5, "Misión 5", "Característica 5", 500)
        };

        /// <summary>
        /// Devuelve un listado de misiones
        /// </summary>
        /// <returns></returns>
        public List<Mision> GetMisiones()
        {
            return _listadoMisionesMock;
        }

        /// <summary>
        /// Busca la misión buscada por id
        /// </summary>
        /// <param name="idMision"></param>
        /// <returns>Devuelve la misión si se encuentra, de lo contrario null</returns>
        public Mision? GetMisionPorId(int idMision)
        {
            //  return _listadoMisionesMock.FirstOrDefault(mision => mision.IdMision == idMision);
            foreach (Mision mision in _listadoMisionesMock)
            {
                if (mision.IdMision == idMision)
                {
                    return mision;
                }
            }
            return null;
        }
    }
}
