using Application.DTOs;

namespace Application.UseCases.Interfaces
{
    public interface IListaMisionesConMisionSeleccionadaDTOUseCase
    {
        public ListaMisionesConMisionSeleccionadaDTO Execute(int idMision = 0);
    }
}
