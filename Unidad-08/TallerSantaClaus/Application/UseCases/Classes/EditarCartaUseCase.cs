using Application.DTOs;
using Application.UseCases.Interfaces;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.Classes
{
    public class EditarCartaUseCase : IEditarCartaUseCase
    {
        private readonly ICartaRepository _cartaRepository;

        public EditarCartaUseCase(ICartaRepository cartaRepository)
        {
            _cartaRepository = cartaRepository;
        }

        public TallerSantaDTO Execute(int idCartaSeleccionada, string? regaloCambiado, string? estadoCambiado)
        {
            List<Carta> listadoCartas = _cartaRepository.GetCartas();
            Carta? cartaActual = _cartaRepository.GetCartaById(idCartaSeleccionada);

            if (cartaActual == null)
            {
                return new TallerSantaDTO(listadoCartas, null, "No se ha encontrado la carta seleccionada.", true);
            }

            // Si el usuario dejó el texto en blanco, mantenemos el regalo original
            string regaloFinal = string.IsNullOrWhiteSpace(regaloCambiado)
                ? cartaActual.RegaloPedido
                : regaloCambiado.Trim();

            string estadoFinal = string.IsNullOrWhiteSpace(estadoCambiado)
                ? cartaActual.Estado
                : estadoCambiado;

            // REGLA 1: Si ya está "Fabricado", no se permite cambiar el regalo pedido
            if (cartaActual.Estado == "Fabricado" &&
                !regaloFinal.Equals(cartaActual.RegaloPedido, StringComparison.OrdinalIgnoreCase))
            {
                return new TallerSantaDTO(
                    listadoCartas,
                    cartaActual,
                    "No se puede modificar el regalo porque ya está marcado como Fabricado.",
                    true
                );
            }

            // REGLA 2: Si el regalo contiene "carbón", se fuerza el estado a "Carbón"
            if (regaloFinal.Contains("carbón", StringComparison.OrdinalIgnoreCase))
            {
                estadoFinal = "Carbón";
            }

            // Aplicamos los cambios y guardamos en el repositorio
            cartaActual.RegaloPedido = regaloFinal;
            cartaActual.Estado = estadoFinal;
            _cartaRepository.UpdateCarta(cartaActual);

            // Refrescamos el listado y devolvemos confirmación
            List<Carta> listadoActualizado = _cartaRepository.GetCartas();
            return new TallerSantaDTO(
                listadoActualizado,
                cartaActual,
                "Los cambios de la carta se han guardado correctamente.",
                false
            );
        }
    }
}