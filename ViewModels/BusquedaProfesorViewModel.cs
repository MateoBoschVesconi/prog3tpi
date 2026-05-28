using TP02.Models;

namespace TP02.ViewModels
{
    public class BusquedaProfesorViewModel
    {
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Zona { get; set; }
        public int? MateriaId { get; set; }
        public decimal? PrecioMaximo { get; set; }

        public List<Profesor> Profesores { get; set; } = new List<Profesor>();

        public List<Materia> MateriasDisponibles { get; set; } = new List<Materia>();
    }
}
