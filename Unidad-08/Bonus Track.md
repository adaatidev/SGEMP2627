Domain/
    Entities/
        public class Mision.cs
        +int IdMision { get; }
        +string TituloMision { get; set; }
        +string DetallesMision { get; set; }
        +int RecompensaMision { get; set; }

    Interfaces/
        Repositories/
            public interface IMisionRepository.cs
            +List<Mision> GetAllMisiones();
            +Mision? GetMisionById(int idMision)


Data/
    Repositories/
        public class MisionRepository.cs : IMisionRepository
        +List<Mision> GetAllMisiones();
        +Mision? GetMisionById(int idMision)


Application/
    DTOs/
        public class ListaMisionesConMisionSeleccionadaDTO.cs
        +List<Mision> ListadoMisiones { get; }
        +Mision? MisionSeleccionada { get; }
        +bool EsDescanso { get; }

    UseCases/
        Interfaces/
            public interface IListaMisionesConMisionSeleccionadaDTOUseCase.cs
            +ListaMisionesConMisionSeleccionadaDTO Execute(int idMision = 0)

        Classes/
            public class ListaMisionesConMisionSeleccionadaDTOUseCase.cs : IListaMisionesConMisionSeleccionadaDTOUseCase
            (se le inyecta IMisionRepository)
            +ListaMisionesConMisionSeleccionadaDTO Execute(int idMision = 0)


UI/
    Controllers/
        public class HomeController.cs
        (se le inyecta IListaMisionesConMisionSeleccionadaDTOUseCase)
        public IActionResult Index()
        return View(misionDTO)
        [HttpPost]
        public IActionResult Index(int idMision)
        return View(misionDTO)

    Views/
        Home/
            Index.cshtml


Container/
    public static class DI.cs
    +static IServiceCollection AddContainer(this IServiceCollection services, IConfiguration configuration)