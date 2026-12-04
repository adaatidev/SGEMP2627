using Domain.Interfaces.Repositories;
using Domain.Entities;
using Application.DTOs;
using Application.UseCases.Interfaces;

namespace Application.UseCases.Classes
{
    public class ListaMisionesConMisionSeleccionadaDTOUseCase : IListaMisionesConMisionSeleccionadaDTOUseCase
    {

        // Principio de inyección (aquí se meterían más repositorios si los necesitase)
        private readonly IMisionRepository _misionRepository;

        // Final de inyección (en los parámetros del constructor se le meterían los otros repositorios y abajito también)
        public ListaMisionesConMisionSeleccionadaDTOUseCase(IMisionRepository misionRepository)
        {
            _misionRepository = misionRepository;
        }

        /// <summary>
        /// Función que rellena los datos del dto en función de si es descanso y si se ha seleccionado o no una misión
        /// </summary>
        /// <param name="idMision"></param>
        /// <returns>Devuelve una misionDTO</returns>
        public ListaMisionesConMisionSeleccionadaDTO Execute(int idMision = 0)
        {
            ListaMisionesConMisionSeleccionadaDTO misionDTO;

            bool esDescanso = DateTime.Now.Hour < 8 ? true : false;

            List<Mision> listadoMisiones = _misionRepository.GetMisiones();

            if (idMision != 0)
            {
                Mision misionSeleccionada = _misionRepository.GetMisionPorId(idMision);
                misionDTO = new ListaMisionesConMisionSeleccionadaDTO(misionSeleccionada, listadoMisiones, esDescanso);
            }
            else
            {
                misionDTO = new ListaMisionesConMisionSeleccionadaDTO(listadoMisiones, esDescanso);
            }
            return misionDTO;
        }
    }
}
