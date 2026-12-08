using Application.DTOs;

namespace Application.UseCases.Interfaces
{
    public interface IAnadirChicaMagicaUseCase
    {
        RegistroChicasMagicasDTO Execute(RegistroChicasMagicasDTO dto);
    }
}
