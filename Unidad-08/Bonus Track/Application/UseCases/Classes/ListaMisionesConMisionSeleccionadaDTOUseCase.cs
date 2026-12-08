using Domain.Entities;
using Application.DTOs;
using Application.UseCases.Interfaces;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.Classes
{
    public class ListaMisionesConMisionSeleccionadaDTOUseCase : IListaMisionesConMisionSeleccionadaDTOUseCase
    {
        private readonly IMisionRepository _misionRepository;

        public ListaMisionesConMisionSeleccionadaDTOUseCase(IMisionRepository misionRepository)
        {
            _misionRepository = misionRepository;
        }

        public ListaMisionesConMisionSeleccionadaDTO Execute(int idMision = 0)
        {
            bool esDescanso = DateTime.Now.Hour < 8;

            if (esDescanso)
            {
                return new ListaMisionesConMisionSeleccionadaDTO(new List<Mision>(), true);
            }

            List<Mision> listadoMisiones = _misionRepository.GetAllMisiones();

            if (idMision != 0)
            {
                Mision? misionSeleccionada = _misionRepository.GetMisionById(idMision);
                return new ListaMisionesConMisionSeleccionadaDTO(listadoMisiones, misionSeleccionada, false);
            }

            return new ListaMisionesConMisionSeleccionadaDTO(listadoMisiones, false);
        }
    }
}
