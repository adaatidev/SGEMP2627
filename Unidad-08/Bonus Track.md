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
            +Mision GetMisionById(int idMision);


Data/
    Repositories/
        public class MisionRepository.cs : IMisionRepository
        +List<Mision> GetAllMisiones();
        +Mision GetMisionById(int idMision);


Application/
    DTOs/
        public class ListaMisionesConMisionSeleccionadaDTO.cs
        +List<Mision> ListadoMisiones { get; }
        +int IdMisionSeleccionada { get; set; }
        +bool EsDescanso { get; }

    UseCases/
        Interfaces/
            public interface IListaMisionesConMisionSeleccionadaUseCase.cs
            +public Execute(int idMision = 0);

        Classes/
            public class ListaMisionesConMisionSeleccionadaUseCase.cs : IListaMisionesConMisionSeleccionadaUseCase
            (se le inyecta IMisionRepository)
            +public Execute(int idMision = 0);


UI/
    Controllers/
        public class HomeController.cs
        (se le inyecta IListaMisionesConMisionSeleccionadaUseCase)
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