namespace TP02.Models
{
    public class Profesor
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public int Edad { get; set; }
        public decimal PrecioHora { get; set; }
        public string Zona { get; set; }
        public string Descripcion { get; set; }
        public string FotoPerfil { get; set; }

        public List<Materia> Materias { get; set; } = new List<Materia>();

        public string NombreCompleto => $"{Nombre} {Apellido}";
    }
}
