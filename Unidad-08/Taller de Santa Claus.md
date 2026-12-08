```java

Domain/
    Entities/
        class Carta.cs
        +int IdCarta { get; }
        +string Nombre { get; set; }
        +string Ciudad { get; set; }
        +string RegaloPedido { get; set; }
        +string Estado { get; set; } ("Pendiente" | "Fabricado" | "Carbón")

    Interfaces/
        Repositories/
            interface ICartaRepository.cs
            +List<Carta> GetCartas() 
            +Carta? GetCartaById(int IdCarta)
            +void AddCarta(Carta nuevaCarta)
            +void UpdateCarta(Carta cartaModificada)


Data/
    Repositories/
        class CartaRepository.cs : ICartaRepository
        +List<Carta> GetCartas() 
        +Carta? GetCartaById(int IdCarta)
        +void AddCarta(Carta nuevaCarta)
        +void UpdateCarta(Carta cartaModificada)


Application/
    DTO/
        class TallerSantaDTO.cs
        +List<Carta> ListadoCartas { get; }
        +int? IdCartaSeleccionada { get; set; }
        +Carta? CartaSeleccionada { get; set; }
        +string? RegaloCambiado { get; set; }
        +string? EstadoCambiado { get; set; }
        +string? NuevoNombre { get; set; }
        +string? NuevaCiudad { get; set; }
        +string? NuevoRegalo { get; set; }
        +string? Mensaje { get; set; }
        +bool? EsError { get; set; }

    UseCases/
        Interfaces/
            interface IGetTallerSantaUseCase.cs
            +TallerSantaDTO Execute(int? IdCartaSeleccionada = null)

            interface IEditarCartaUseCase.cs
            +TallerSantaDTO Execute(int IdCartaSeleccionada, string? RegaloCambiado, string? EstadoCambiado)

            interface IAnadirCartaUseCase.cs
            +TallerSantaDTO Execute(string? NuevoNombre, string? NuevaCiudad, string? NuevoRegalo)

        Classes/
            class GetTallerSantaUseCase.cs : IGetTallerSantaUseCase
            (se le inyecta ICartaRepository)
            +TallerSantaDTO Execute(int? IdCartaSeleccionada = null)

            class EditarCartaUseCase.cs : IEditarCartaUseCase
            (se le inyecta ICartaRepository)
            +TallerSantaDTO Execute(int IdCartaSeleccionada, string? RegaloCambiado, string? EstadoCambiado)

            class AnadirCartaUseCase.cs : IAnadirCartaUseCase
            (se le inyecta ICartaRepository)
            +TallerSantaDTO Execute(string? NuevoNombre, string? NuevaCiudad, string? NuevoRegalo)


UI/
    Controllers/
        class TallerSantaController.cs
        (se le inyecta IGetTallerSantaUseCase, IEditarCartaUseCase, IAnadirCartaUseCase)
        [HttpGet]
        +IActionResult Index()
        return View(TallerSantaDTO)

        [HttpPost]
        +IActionResult VerCarta(int IdCartaSeleccionada)
        return View(TallerSantaDTO)

        [HttpPost]
        +IActionResult EditarCarta(int IdCartaSeleccionada, string? RegaloCambiado, string? EstadoCambiado)
        return View(TallerSantaDTO)

        [HttpPost]
        +IActionResult AnadirCarta(string? NuevoNombre, string? NuevaCiudad, string? NuevoRegalo)
        return View(TallerSantaDTO)

    Views/
        TallerSanta/
            class Index.cshtml


Container/
    class DI.cs