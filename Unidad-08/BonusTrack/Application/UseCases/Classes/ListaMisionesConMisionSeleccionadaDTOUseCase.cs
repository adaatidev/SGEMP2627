using Domain.Interfaces.Repositories;
using Domain.Entities;
using Application.DTOs;
using Application.UseCases.Interfaces;

namespace Application.UseCases.Classes {
    public class ListaMisionesConMisionSeleccionadaDTOUseCase : IListaMisionesConMisionSeleccionadaDTOUseCase {

        // Principio de inyección
        private readonly IMisionRepository _misionRepository;

        // Final de inyección
        public ListaMisionesConMisionSeleccionadaDTOUseCase(IMisionRepository misionRepository) {
            _misionRepository = misionRepository;
        }

        public ListaMisionesConMisionSeleccionadaDTO Execute(int idMision = 0) {
            ListaMisionesConMisionSeleccionadaDTO misionesDTO;

            bool esDescanso = DateTime.Now.Hour < 8 ? true : false;

            List<Mision> listadoMisiones = _misionRepository.GetMisiones();

            if(idMision != 0) {
                Mision misionSeleccionada = _misionRepository.GetMisionPorId(idMision);
                misionesDTO = new ListaMisionesConMisionSeleccionadaDTO(misionSeleccionada, listadoMisiones, esDescanso);
            } else {
                misionesDTO = new ListaMisionesConMisionSeleccionadaDTO(listadoMisiones, esDescanso);
            }
            return misionesDTO;
        }
    }
}
