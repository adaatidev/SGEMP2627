using Application.DTOs;
using Application.UseCases.Interfaces;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.Classes
{
    public class GetListadoChicasMagicasByDistritoIdUseCase : IGetListadoChicasMagicasByDistritoIdUseCase
    {
        private readonly IDistritoRepository _distritoRepository;
        private readonly IChicaMagicaRepository _chicaMagicaRepository;

        public GetListadoChicasMagicasByDistritoIdUseCase(
            IDistritoRepository distritoRepository,
            IChicaMagicaRepository chicaMagicaRepository)
        {
            _distritoRepository = distritoRepository;
            _chicaMagicaRepository = chicaMagicaRepository;
        }

        public RegistroChicasMagicasDTO Execute(int? idDistrito = null)
        {
            var dto = new RegistroChicasMagicasDTO
            {
                ListadoDistritos = _distritoRepository.GetAllDistritos(),
                IdDistritoSeleccionado = idDistrito
            };

            if (idDistrito.HasValue && idDistrito.Value > 0)
            {
                dto.ListadoChicasPorDistrito = _chicaMagicaRepository.GetChicasMagicasByDistritoId(idDistrito.Value);
            }
            return dto;
        }
    }
}
