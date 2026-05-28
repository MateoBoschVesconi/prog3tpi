using TP02.Models;

namespace TP02.Repositories
{
    public class ProfesorRepositorioMock : IProfesorRepositorio
    {

        private static readonly List<Materia> _materias = new()
        {
            new Materia { Id = 1, Nombre = "Matemática" },
            new Materia { Id = 2, Nombre = "Física" },
            new Materia { Id = 3, Nombre = "Química" },
            new Materia { Id = 4, Nombre = "Programación" },
            new Materia { Id = 5, Nombre = "Inglés" },
            new Materia { Id = 6, Nombre = "Historia" },
        };


        private static readonly List<Profesor> _profesores = new()
        {
            new Profesor
            {
                Id = 1,
                Nombre = "Laura",
                Apellido = "García",
                Email = "laura.garcia@email.com",
                Edad = 32,
                PrecioHora = 1200,
                Zona = "Palermo",
                Descripcion = "Profesora de Matemática y Física con 10 años de experiencia. Especializada en preparación para ingreso universitario.",
                Materias = new List<Materia> { _materias[0], _materias[1] }
            },
            new Profesor
            {
                Id = 2,
                Nombre = "Martín",
                Apellido = "López",
                Email = "martin.lopez@email.com",
                Edad = 28,
                PrecioHora = 900,
                Zona = "Belgrano",
                Descripcion = "Programador con experiencia docente. Enseño Python, C# y desarrollo web desde cero.",
                Materias = new List<Materia> { _materias[3] }
            },
            new Profesor
            {
                Id = 3,
                Nombre = "Sofía",
                Apellido = "Martínez",
                Email = "sofia.martinez@email.com",
                Edad = 35,
                PrecioHora = 1500,
                Zona = "Recoleta",
                Descripcion = "Profesora bilingüe de Inglés. Preparación para TOEFL, IELTS y Cambridge.",
                Materias = new List<Materia> { _materias[4] }
            },
            new Profesor
            {
                Id = 4,
                Nombre = "Diego",
                Apellido = "Fernández",
                Email = "diego.fernandez@email.com",
                Edad = 29,
                PrecioHora = 800,
                Zona = "Palermo",
                Descripcion = "Licenciado en Química. Apoyo escolar y universitario en Química y Física.",
                Materias = new List<Materia> { _materias[2], _materias[1] }
            },
            new Profesor
            {
                Id = 5,
                Nombre = "Ana",
                Apellido = "Rodríguez",
                Email = "ana.rodriguez@email.com",
                Edad = 41,
                PrecioHora = 700,
                Zona = "Villa Urquiza",
                Descripcion = "Profesora de Historia y Geografía. Apoyo escolar primario y secundario.",
                Materias = new List<Materia> { _materias[5] }
            },
            new Profesor
            {
                Id = 6,
                Nombre = "Carlos",
                Apellido = "Pérez",
                Email = "carlos.perez@email.com",
                Edad = 30,
                PrecioHora = 1100,
                Zona = "Belgrano",
                Descripcion = "Ingeniero en Sistemas. Clases de Programación y Matemática para nivel universitario.",
                Materias = new List<Materia> { _materias[3], _materias[0] }
            },
        };



        public List<Profesor> ObtenerTodos() => _profesores;

        public Profesor? ObtenerPorId(int id) =>
            _profesores.FirstOrDefault(p => p.Id == id);

        public List<Materia> ObtenerMaterias() => _materias;

        public List<Profesor> Buscar(string? nombre, string? apellido, string? zona, int? materiaId, decimal? precioMaximo, int? edad = null)
        {
            var resultado = _profesores.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(nombre) && string.IsNullOrWhiteSpace(apellido))
            {
                resultado = resultado.Where(p =>
                    p.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase) ||
                    p.Apellido.Contains(nombre, StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(nombre))
                    resultado = resultado.Where(p =>
                        p.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase));

                if (!string.IsNullOrWhiteSpace(apellido))
                    resultado = resultado.Where(p =>
                        p.Apellido.Contains(apellido, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(zona))
                resultado = resultado.Where(p =>
                    p.Zona.Contains(zona, StringComparison.OrdinalIgnoreCase));

            if (materiaId.HasValue)
                resultado = resultado.Where(p =>
                    p.Materias.Any(m => m.Id == materiaId.Value));

            if (precioMaximo.HasValue)
                resultado = resultado.Where(p =>
                    p.PrecioHora <= precioMaximo.Value);

            if (edad.HasValue)
                resultado = resultado.Where(p =>
                    p.Edad == edad.Value);

            return resultado.ToList();
        }
    }
}
