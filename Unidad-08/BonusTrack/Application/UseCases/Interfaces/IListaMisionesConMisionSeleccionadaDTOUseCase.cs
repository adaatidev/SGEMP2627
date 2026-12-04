using Application.DTOs;

namespace Application.UseCases.Interfaces
{
    public interface IListaMisionesConMisionSeleccionadaDTOUseCase
    {
        /// <summary>
        /// Determina el contenido del DTO en función de si es descanso y si se ha seleccionado o no una misión
        /// </summary>
        /// <param name="idMision"></param>
        /// <returns>Devuelve el DTO con el contenido correspondiente</returns>
        public ListaMisionesConMisionSeleccionadaDTO Execute(int idMision = 0);
    }
}
