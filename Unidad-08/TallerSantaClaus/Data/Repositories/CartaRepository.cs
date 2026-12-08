using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Data.Repositories
{
    public class CartaRepository : ICartaRepository
    {
        private readonly List<Carta> _listadoCarta = [
            new Carta(1, "Lucía Fernández", "Madrid", "Bicicleta de montaña", "Pendiente"),
            new Carta(2, "Ada", "Sevilla", "Raquel :3", "Fabricado"),
            new Carta(3, "Raquel :3", "Sevilla", "Set de LEGO Star Wars", "Pendiente"),
            new Carta(4, "Hugo Sánchez", "Bilbao", "Consola portátil", "Carbón"),
        ];

        public List<Carta> GetCartas()
        {
            return _listadoCarta;
        }

        public Carta? GetCartaById(int IdCarta)
        {
            //return listadoCarta.FirstOrDefault(carta => carta.IdCarta == IdCarta);
            foreach (Carta carta in _listadoCarta)
            {
                if (carta.IdCarta == IdCarta)
                {
                    return carta;
                }
            }
            return null;
        }

        public void AddCarta(Carta nuevaCarta)
        {
            _listadoCarta.Append(nuevaCarta);
        }

        public void UpdateCarta(Carta cartaModificada)
        {
            int indice = _listadoCarta.FindIndex(carta => carta.IdCarta == cartaModificada.IdCarta);
            if (indice != -1)
            {
                _listadoCarta[indice] = cartaModificada;
            }
        }
    }
}
