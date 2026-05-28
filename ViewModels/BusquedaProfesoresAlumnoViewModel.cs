using TP02.Models;

namespace TP02.ViewModels
{
    public class BusquedaProfesoresAlumnoViewModel
    {
        public string? Nombre { get; set; }
        public int? MateriaId { get; set; }
        public int? Edad { get; set; }
        public decimal? PrecioMaximo { get; set; }
        public string? Zona { get; set; }

        public List<Profesor> Profesores { get; set; } = new List<Profesor>();

        public List<Materia> MateriasDisponibles { get; set; } = new List<Materia>();
    }
}
