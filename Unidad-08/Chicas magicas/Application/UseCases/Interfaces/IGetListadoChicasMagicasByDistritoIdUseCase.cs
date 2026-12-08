using Application.DTOs;

namespace Application.UseCases.Interfaces
{
    public interface IGetListadoChicasMagicasByDistritoIdUseCase
    {
        public RegistroChicasMagicasDTO Execute(int? idDistrito = null);
    }
}
