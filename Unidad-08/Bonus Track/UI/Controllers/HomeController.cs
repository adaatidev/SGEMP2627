using System.Diagnostics;
using Application.DTOs;
using Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;
using UI.Models;

namespace UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IListaMisionesConMisionSeleccionadaDTOUseCase _misionesUseCase;

        public HomeController(IListaMisionesConMisionSeleccionadaDTOUseCase misionesUseCase)
        {
            _misionesUseCase = misionesUseCase;
        }

        public IActionResult Index()
        {
            ListaMisionesConMisionSeleccionadaDTO misionDTO = _misionesUseCase.Execute();
            return View(misionDTO);
        }

        [HttpPost]
        public IActionResult Index(int idMision)
        {
            ListaMisionesConMisionSeleccionadaDTO misionDTO = _misionesUseCase.Execute(idMision);
            return View(misionDTO);
        }
    }
}
