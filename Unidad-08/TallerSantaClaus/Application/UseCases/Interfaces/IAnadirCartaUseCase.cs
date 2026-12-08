using Application.DTOs;

namespace Application.UseCases.Interfaces
{
    public interface IAnadirCartaUseCase
    {
        public TallerSantaDTO Execute(string? NuevoNombre, string? NuevaCiudad, string? NuevoRegalo);
    }
}
