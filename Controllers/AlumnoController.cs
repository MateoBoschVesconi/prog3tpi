using Microsoft.AspNetCore.Mvc;
using TP02.Repositories;
using TP02.ViewModels;

namespace TP02.Controllers
{
    public class AlumnoController : Controller
    {
        private readonly IProfesorRepositorio _repositorio;

        public AlumnoController(IProfesorRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public IActionResult BuscarProfesores(string? nombre, int? materiaId, int? edad, decimal? precioMaximo, string? zona)
        {
            var vm = new BusquedaProfesoresAlumnoViewModel
            {
                Nombre = nombre,
                MateriaId = materiaId,
                Edad = edad,
                PrecioMaximo = precioMaximo,
                Zona = zona,
                MateriasDisponibles = _repositorio.ObtenerMaterias(),
                Profesores = _repositorio.Buscar(nombre, null, zona, materiaId, precioMaximo, edad)
            };

            return View(vm);
        }
    }
}
