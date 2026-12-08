using Application.DTOs;

namespace Application.UseCases.Interfaces
{
    public interface IEditarCartaUseCase
    {
        public TallerSantaDTO Execute(int IdCartaSeleccionada, string? RegaloCambiado, string? EstadoCambiado);
    }
}
