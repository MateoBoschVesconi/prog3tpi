using TP02.Models;

namespace TP02.ViewModels
{
    public class BusquedaProfesorViewModel
    {
        // Filtros ingresados por el usuario
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Zona { get; set; }
        public int? MateriaId { get; set; }
        public decimal? PrecioMaximo { get; set; }

        // Resultados
        public List<Profesor> Profesores { get; set; } = new List<Profesor>();

        // Para poblar el select de materias
        public List<Materia> MateriasDisponibles { get; set; } = new List<Materia>();
    }
}
