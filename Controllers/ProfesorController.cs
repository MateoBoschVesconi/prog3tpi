using Microsoft.AspNetCore.Mvc;
using TP02.Repositories;
using TP02.ViewModels;

namespace TP02.Controllers
{
    public class ProfesorController : Controller
    {
        private readonly IProfesorRepositorio _repositorio;

        public ProfesorController(IProfesorRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        // GET: /Profesor
        public IActionResult Index(string? nombre, string? apellido, string? zona, int? materiaId, decimal? precioMaximo)
        {
            var vm = new BusquedaProfesorViewModel
            {
                Nombre        = nombre,
                Apellido      = apellido,
                Zona          = zona,
                MateriaId     = materiaId,
                PrecioMaximo  = precioMaximo,
                MateriasDisponibles = _repositorio.ObtenerMaterias(),
                Profesores    = _repositorio.Buscar(nombre, apellido, zona, materiaId, precioMaximo)
            };

            return View(vm);
        }

        // GET: /Profesor/Detalle/1
        public IActionResult Detalle(int id)
        {
            var profesor = _repositorio.ObtenerPorId(id);

            if (profesor == null)
                return NotFound();

            return View(profesor);
        }
    }
}
