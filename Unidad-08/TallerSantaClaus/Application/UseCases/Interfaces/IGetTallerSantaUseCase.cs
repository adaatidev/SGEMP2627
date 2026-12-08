using Application.DTOs;

namespace Application.UseCases.Interfaces
{
    public interface IGetTallerSantaUseCase
    {
        public TallerSantaDTO Execute(int IdCartaSeleccionada = 0);
    }
}
