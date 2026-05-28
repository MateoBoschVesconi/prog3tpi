using TP02.Models;

namespace TP02.Repositories
{
    public interface IProfesorRepositorio
    {
        List<Profesor> ObtenerTodos();
        Profesor? ObtenerPorId(int id);
        List<Profesor> Buscar(string? nombre, string? apellido, string? zona, int? materiaId, decimal? precioMaximo, int? edad = null);
        List<Materia> ObtenerMaterias();
    }
}
