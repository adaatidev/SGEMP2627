using Domain.Entities;

namespace Domain.Interfaces.Repositories
{
    public interface ICartaRepository
    {
        public List<Carta> GetCartas();
        public Carta? GetCartaById(int IdCarta);
        public void AddCarta(Carta nuevaCarta);
        public void UpdateCarta(Carta cartaModificada);
    }
}
