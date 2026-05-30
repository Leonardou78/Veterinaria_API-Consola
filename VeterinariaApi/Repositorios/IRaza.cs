using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;
public interface IRazaRepository
{
    Task<IEnumerable<Raza>> ObtenerTodos();

    Task<Raza?> ObtenerPorId(int id);

    Task Agregar(Raza raza);

    Task Actualizar(Raza raza);

    Task Eliminar(Raza raza);
}