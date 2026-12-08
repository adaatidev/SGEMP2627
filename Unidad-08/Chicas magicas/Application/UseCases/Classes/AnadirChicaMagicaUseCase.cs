using Application.DTOs;
using Application.UseCases.Interfaces;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.Classes
{
    public class AnadirChicaMagicaUseCase : IAnadirChicaMagicaUseCase
    {
        private readonly IDistritoRepository _distritoRepository;
        private readonly IChicaMagicaRepository _chicaMagicaRepository;

        public AnadirChicaMagicaUseCase(
            IDistritoRepository distritoRepository,
            IChicaMagicaRepository chicaMagicaRepository)
        {
            _distritoRepository = distritoRepository;
            _chicaMagicaRepository = chicaMagicaRepository;
        }

        public RegistroChicasMagicasDTO Execute(RegistroChicasMagicasDTO dto)
        {
            dto.ListadoDistritos = _distritoRepository.GetAllDistritos();

            if (dto.IdDistritoSeleccionado.HasValue && dto.IdDistritoSeleccionado.Value > 0)
            {
                dto.ListadoChicasPorDistrito = _chicaMagicaRepository.GetChicasMagicasByDistritoId(dto.IdDistritoSeleccionado.Value);
            }

            // Validación de campos obligatorios y rango de corrupción
            if (string.IsNullOrWhiteSpace(dto.NombreChicaNueva) ||
                string.IsNullOrWhiteSpace(dto.ArmaMagicaNueva) ||
                !dto.IdDistritoNuevo.HasValue || dto.IdDistritoNuevo.Value <= 0 ||
                !dto.NivelCorrupcionNuevo.HasValue ||
                dto.NivelCorrupcionNuevo.Value < 0 || dto.NivelCorrupcionNuevo.Value > 100)
            {
                dto.EsError = true;
                dto.Mensaje = "Todos los campos son obligatorios y el nivel de corrupción debe estar entre 0 y 100";
                return dto;
            }

            // Control de duplicados
            var todasLasChicas = _chicaMagicaRepository.GetAllChicasMagicas();
            bool existeDuplicado = todasLasChicas.Any(c =>
                string.Equals(c.NombreChica.Trim(), dto.NombreChicaNueva.Trim(), StringComparison.OrdinalIgnoreCase));

            if (existeDuplicado)
            {
                dto.EsError = true;
                dto.Mensaje = "Ya existe una chica mágica registrada con ese nombre en la ciudad";
                return dto;
            }

            // Límite de capacidad por distrito
            var distrito = _distritoRepository.GetDistritoById(dto.IdDistritoNuevo.Value);
            if (distrito == null)
            {
                dto.EsError = true;
                dto.Mensaje = "Error: El distrito seleccionado no existe";
                return dto;
            }

            var chicasEnDistrito = _chicaMagicaRepository.GetChicasMagicasByDistritoId(distrito.IdDistrito);
            if (chicasEnDistrito.Count >= distrito.CapacidadMaxima)
            {
                dto.EsError = true;
                dto.Mensaje = $"El {distrito.NombreDistrito} está saturado (máximo {distrito.CapacidadMaxima})";
                return dto;
            }

            // Cálculo para el estado y guardado
            string estado = dto.NivelCorrupcionNuevo.Value >= 70 ? "En riesgo" : "Activa";
            int nuevoId = todasLasChicas.Any() ? todasLasChicas.Max(c => c.IdChica) + 1 : 1;

            var nuevaChica = new ChicaMagica(
                nuevoId,
                dto.NombreChicaNueva.Trim(),
                dto.ArmaMagicaNueva.Trim(),
                dto.NivelCorrupcionNuevo.Value,
                estado,
                distrito.IdDistrito
            );

            _chicaMagicaRepository.AnadirChicaMagica(nuevaChica);

            // Actualizar listado si el usuario tenía consultado algún distrito
            if (dto.IdDistritoSeleccionado.HasValue && dto.IdDistritoSeleccionado.Value > 0)
            {
                dto.ListadoChicasPorDistrito = _chicaMagicaRepository.GetChicasMagicasByDistritoId(dto.IdDistritoSeleccionado.Value);
            }

            // Limpiar formulario de alta y notificar éxito
            dto.NombreChicaNueva = string.Empty;
            dto.ArmaMagicaNueva = string.Empty;
            dto.NivelCorrupcionNuevo = null;
            dto.IdDistritoNuevo = null;
            dto.EsError = false;
            dto.Mensaje = "Contrato registrado correctamente";

            return dto;
        }
    }
}
