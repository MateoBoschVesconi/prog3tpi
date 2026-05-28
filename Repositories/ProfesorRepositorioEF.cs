using Microsoft.EntityFrameworkCore;
using TP02.Data;
using TP02.Models;

namespace TP02.Repositories
{
    public class ProfesorRepositorioEF : IProfesorRepositorio
    {
        private readonly AppDbContext _context;

        public ProfesorRepositorioEF(AppDbContext context)
        {
            _context = context;
        }

        public List<Profesor> ObtenerTodos() =>
            _context.Profesores.Include(p => p.Materias).ToList();

        public Profesor? ObtenerPorId(int id) =>
            _context.Profesores.Include(p => p.Materias)
                                .FirstOrDefault(p => p.Id == id);

        public List<Materia> ObtenerMaterias() =>
            _context.Materias.ToList();

        public List<Profesor> Buscar(string? nombre, string? apellido, string? zona,
                                     int? materiaId, decimal? precioMaximo, int? edad = null)
        {
            var query = _context.Profesores.Include(p => p.Materias).AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombre) && string.IsNullOrWhiteSpace(apellido))
            {
                query = query.Where(p => p.Nombre.Contains(nombre) || p.Apellido.Contains(nombre));
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(nombre))
                    query = query.Where(p => p.Nombre.Contains(nombre));

                if (!string.IsNullOrWhiteSpace(apellido))
                    query = query.Where(p => p.Apellido.Contains(apellido));
            }

            if (!string.IsNullOrWhiteSpace(zona))
                query = query.Where(p => p.Zona.Contains(zona));

            if (materiaId.HasValue)
                query = query.Where(p => p.Materias.Any(m => m.Id == materiaId.Value));

            if (precioMaximo.HasValue)
                query = query.Where(p => p.PrecioHora <= precioMaximo.Value);

            if (edad.HasValue)
                query = query.Where(p => p.Edad == edad.Value);

            return query.ToList();
        }
    }
}