using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;
public interface IAtencionRepository
{
    Task<IEnumerable<Atencion>> ObtenerTodos();

    Task<Atencion?> ObtenerPorId(int id);

    Task Agregar(Atencion atencion);

    Task Actualizar(Atencion atencion);

    Task Eliminar(Atencion atencion);
}