using System.Diagnostics;
using Application.DTOs;
using Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;
using UI.Models;

namespace UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IGetTallerSantaUseCase _getTallerSantaUseCase;
        private readonly IEditarCartaUseCase _editarCartaUseCase;
        private readonly IAnadirCartaUseCase _anadirCartaUseCase;

        public HomeController(IGetTallerSantaUseCase getTallerSantaUseCase, IEditarCartaUseCase editarCartaUseCase, IAnadirCartaUseCase anadirCartaUseCase)
        {
            _getTallerSantaUseCase = getTallerSantaUseCase;
            _editarCartaUseCase = editarCartaUseCase;
            _anadirCartaUseCase = anadirCartaUseCase;
        }

        public IActionResult Index()
        {
            TallerSantaDTO tallerSantaDTO = _getTallerSantaUseCase.Execute();
            return View(tallerSantaDTO);
        }

        [HttpPost]
        public IActionResult VerCarta(int IdCartaSeleccionada)
        {
            TallerSantaDTO tallerSantaDTO = _getTallerSantaUseCase.Execute(IdCartaSeleccionada);
            return View("Index", tallerSantaDTO);
        }

        [HttpPost]
        public IActionResult EditarCarta(int IdCartaSeleccionada, string? RegaloCambiado, string? EstadoCambiado)
        {
            TallerSantaDTO tallerSantaDTO = _editarCartaUseCase.Execute(IdCartaSeleccionada, RegaloCambiado, EstadoCambiado);
            return View("Index", tallerSantaDTO);
        }

        [HttpPost]
        public IActionResult AnadirCarta(string? NuevoNombre, string? NuevaCiudad, string? NuevoRegalo)
        {
            TallerSantaDTO tallerSantaDTO = _anadirCartaUseCase.Execute(NuevoNombre, NuevaCiudad, NuevoRegalo);
            return View("Index", tallerSantaDTO);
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
