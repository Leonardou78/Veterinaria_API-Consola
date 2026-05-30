using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;
public interface ITratamientoRepository
{
    Task<IEnumerable<Tratamiento>> ObtenerTodos();

    Task<Tratamiento?> ObtenerPorId(int id);

    Task Agregar(Tratamiento tratamiento);

    Task Actualizar(Tratamiento tratamiento);

    Task Eliminar(Tratamiento tratamiento);
}