Domain/
    Entities/
        public class Distrito.cs
        +int IdDistrito { get; }
        +string NombreDistrito { get; set; }
        +int CapacidadMaxima { get; set; }

        public class ChicaMagica.cs
        +int IdChica { get; set; }
        +string NombreChica { get; set; }
        +string ArmaMagica { get; set; }
        +int NivelCorrupcion { get; set; }
        +string Estado { get; set; } ("Activa" | "En riesgo")
        +int IdDistrito { get; set; }

    Interfaces/
        Repositories/
            public interface IDistritoRepository.cs
            +List<Distrito> GetAllDistritos();
            +Distrito? GetDistritoById(int idDistrito);

            public interface IChicaMagicaRepository.cs
            +List<ChicaMagica> GetAllChicasMagicas();
            +List<ChicaMagica> GetChicasMagicasByDistritoId(int idDistrito);
            +void AnadirChicaMagica(ChicaMagica nuevaChicaMagica);


Data/
    Repositories/
        public class DistritoRepository.cs : IDistritoRepository
        +List<Distrito> GetAllDistritos();
        +Distrito? GetDistritoById(int idDistrito);

        public class ChicaMagicaRepository.cs : IChicaMagicaRepository
        +List<ChicaMagica> GetAllChicasMagicas();
        +List<ChicaMagica> GetChicasMagicasByDistritoId(int idDistrito);
        +void AnadirChicaMagica(ChicaMagica nuevaChicaMagica);


Application/
    DTOs/
        public class RegistroChicasMagicasDTO.cs
        +List<Distrito> ListadoDistritos { get; set; }
        +int? IdDistritoSeleccionado { get; set; }
        +List<ChicaMagica>? ListadoChicasPorDistrito { get; set; }
        +int? IdDistritoNuevo { get; set; }
        +string? NombreChicaNueva { get; set; }
        +string? ArmaMagicaNueva { get; set; }
        +int? NivelCorrupcionNuevo { get; set; }
        +string? Mensaje { get; set; }
        +bool EsError { get; set; }

    UseCases/
        Interfaces/
            public interface IGetListadoChicasMagicasByDistritoIdUseCase.cs
            +RegistroChicasMagicasDTO Execute(int? idDistrito = null);

            public interface IAnadirChicaMagicaUseCase.cs
            +RegistroChicasMagicasDTO Execute(RegistroChicasMagicasDTO dto);

        Classes/
            public class GetListadoChicasMagicasByDistritoIdUseCase.cs : IGetListadoChicasMagicasByDistritoIdUseCase
            (se le inyecta IDistritoRepository y IChicaMagicaRepository)
            +RegistroChicasMagicasDTO Execute(int? idDistrito = null);

            public class AnadirChicaMagicaUseCase.cs : IAnadirChicaMagicaUseCase
            (se le inyecta IDistritoRepository y IChicaMagicaRepository)
            +RegistroChicasMagicasDTO Execute(RegistroChicasMagicasDTO dto);


UI/
    Controllers/
        public class HomeController.cs
        (se le inyecta IGetListadoChicasMagicasByDistritoIdUseCase y IAnadirChicaMagicaUseCase)
        +IActionResult Index()
        return View(dto)
        [HttpPost]
        +IActionResult Index(int? idDistritoSeleccionado)
        return View(dto)
        [HttpPost]
        +IActionResult AnadirChicaMagica(RegistroChicasMagicasDTO dto)
        return View("Index", dto)

    Views/
        Home/
            Index.cshtml


Container/
    public static class DI.cs
    +static IServiceCollection AddContainer(this IServiceCollection services IConfiguration configuration)