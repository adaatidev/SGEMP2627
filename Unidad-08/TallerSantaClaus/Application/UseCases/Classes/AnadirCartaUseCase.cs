using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs;
using Application.UseCases.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Entities;

namespace Application.UseCases.Classes
{
    public class AnadirCartaUseCase : IAnadirCartaUseCase
    {
        // Inyección del repositorio
        private readonly ICartaRepository _cartaRepository;

        public AnadirCartaUseCase(ICartaRepository cartaRepository)
        {
            _cartaRepository = cartaRepository;
        }

        public TallerSantaDTO Execute(string? NuevoNombre, string? NuevaCiudad, string? NuevoRegalo)
        {
            List<Carta> listadoCartas = _cartaRepository.GetCartas();

            // 1. Validar que no vengan campos vacíos
            if (string.IsNullOrWhiteSpace(NuevoNombre) ||
                string.IsNullOrWhiteSpace(NuevaCiudad) ||
                string.IsNullOrWhiteSpace(NuevoRegalo))
            {
                return new TallerSantaDTO(listadoCartas, null, "Todos los campos son obligatorios para añadir una carta.", true);
            }

            // 2. Comprobar duplicados ignorando mayúsculas/minúsculas (!= null significa que YA existe)
            bool yaExiste = listadoCartas.Any(c =>
                c.Nombre.Equals(NuevoNombre.Trim(), StringComparison.OrdinalIgnoreCase));

            if (yaExiste)
            {
                return new TallerSantaDTO(listadoCartas, null, "El niño introducido ya tiene carta, intenta editarlo.", true);
            }

            // 3. Calcular nuevo Id
            int nuevoId = listadoCartas.Any() ? listadoCartas.Max(c => c.IdCarta) + 1 : 1;

            // 4. Determinar estado inicial (Regla del Carbón)
            string estadoInicial = (NuevoRegalo.Contains("carbón", StringComparison.OrdinalIgnoreCase) ||
                                    NuevoRegalo.Contains("carbon", StringComparison.OrdinalIgnoreCase))
                ? "Carbón"
                : "Pendiente";

            // 5. Crear entidad y guardar en repositorio
            Carta nuevaCarta = new Carta(nuevoId, NuevoNombre.Trim(), NuevaCiudad.Trim(), NuevoRegalo.Trim(), estadoInicial);
            _cartaRepository.AddCarta(nuevaCarta);

            // 6. Refrescar listado y devolver confirmación
            List<Carta> listadoActualizado = _cartaRepository.GetCartas();
            return new TallerSantaDTO(listadoActualizado, nuevaCarta, "Carta añadida correctamente al taller.", false);
        }
    }
}
