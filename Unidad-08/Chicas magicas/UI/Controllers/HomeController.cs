using Application.DTOs;
using Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IGetListadoChicasMagicasByDistritoIdUseCase _getListadoUseCase;
        private readonly IAnadirChicaMagicaUseCase _anadirChicaUseCase;

        public HomeController(
            IGetListadoChicasMagicasByDistritoIdUseCase getListadoUseCase,
            IAnadirChicaMagicaUseCase anadirChicaUseCase)
        {
            _getListadoUseCase = getListadoUseCase;
            _anadirChicaUseCase = anadirChicaUseCase;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var dto = _getListadoUseCase.Execute();
            return View(dto);
        }

        [HttpPost]
        public IActionResult Index(int? idDistritoSeleccionado)
        {
            var dto = _getListadoUseCase.Execute(idDistritoSeleccionado);
            return View(dto);
        }

        [HttpPost]
        public IActionResult AnadirChicaMagica(RegistroChicasMagicasDTO dto)
        {
            var resultado = _anadirChicaUseCase.Execute(dto);
            return View("Index", resultado);
        }
    }
}