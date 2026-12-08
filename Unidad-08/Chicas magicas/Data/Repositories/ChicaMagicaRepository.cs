using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Data.Repositories
{
    public class ChicaMagicaRepository : IChicaMagicaRepository
    {
        private readonly List<ChicaMagica> _chicasMagicas = new List<ChicaMagica>
        {
            new ChicaMagica(1, "Madoka Kaname", "Arco de Luz", 15, "Activa", 1),
            new ChicaMagica(2, "Homura Akemi", "Escudo Temporal", 65, "Activa", 1),
            new ChicaMagica(3, "Sayaka Miki", "Sable de Agua", 82, "En riesgo", 2),
            new ChicaMagica(4, "Kyoko Sakura", "Lanza Escarlata", 45, "Activa", 2),
            new ChicaMagica(5, "Mami Tomoe", "Mosquetes Dorados", 20, "Activa", 3)
        };

        public List<ChicaMagica> GetAllChicasMagicas()
        {
            return _chicasMagicas;
        }

        public List<ChicaMagica> GetChicasMagicasByDistritoId(int idDistrito)
        {
            return _chicasMagicas.Where(chicaMagica => chicaMagica.IdDistrito == idDistrito).ToList();
        }

        public void AnadirChicaMagica(ChicaMagica nuevaChicaMagica)
        {
            _chicasMagicas.Add(nuevaChicaMagica);
        }
    }
}
