using Application.DTOs;
using Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using UI.Models;

namespace UI.Controllers
{
    public class HomeController : Controller
    {
        // Primero se le inyecta la interfaz del caso de uso que se va a utilizar en el controlador
        private readonly IListaMisionesConMisionSeleccionadaDTOUseCase _listaMisionSeleccionadaDTOUseCase;
        public HomeController(IListaMisionesConMisionSeleccionadaDTOUseCase listaMisionSeleccionadaDTOUseCase)
        {
            _listaMisionSeleccionadaDTOUseCase = listaMisionSeleccionadaDTOUseCase;
        }

        // Primer método que se ejecuta al entrar en la página, llama al caso de uso para rellenar el DTO y lo pasa a la vista
        public IActionResult Index()
        {
            ListaMisionesConMisionSeleccionadaDTO misionDTO = _listaMisionSeleccionadaDTOUseCase.Execute();
            return View(misionDTO);
        }

        // Segundo método que se ejecuta al seleccionar una misión, llama al caso de uso para rellenar el DTO y lo pasa a la vista
        [HttpPost]
        public IActionResult Index(int idMision)
        {
            ListaMisionesConMisionSeleccionadaDTO misionDTO = _listaMisionSeleccionadaDTOUseCase.Execute(idMision);
            return View(misionDTO);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
