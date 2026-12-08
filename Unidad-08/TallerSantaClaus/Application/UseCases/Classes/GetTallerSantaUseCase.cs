using Application.DTOs;
using Application.UseCases.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Entities;
using System.Xml;

namespace Application.UseCases.Classes
{
    public class GetTallerSantaUseCase : IGetTallerSantaUseCase
    {
        // Inyección del repositorio
        private readonly ICartaRepository _cartaRepository;

        public GetTallerSantaUseCase(ICartaRepository cartaRepository)
        {
            _cartaRepository = cartaRepository;
        }

        public TallerSantaDTO Execute(int IdCartaSeleccionada = 0)
        {
            TallerSantaDTO tallerSantaDTO;

            List<Carta> listadoCarta = _cartaRepository.GetCartas();

            if (IdCartaSeleccionada != 0)
            {
                Carta cartaSeleccionada = _cartaRepository.GetCartaById(IdCartaSeleccionada);
                tallerSantaDTO = new TallerSantaDTO(listadoCarta, cartaSeleccionada);
            }
            else
            {
                tallerSantaDTO = new TallerSantaDTO(listadoCarta);
            }
            return tallerSantaDTO;
        }

    }
}
