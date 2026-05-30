using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;
public interface IDuenioRepository
{
    Task<IEnumerable<Duenio>> ObtenerTodos();

    Task<Duenio?> ObtenerPorId(int id);

    Task Agregar(Duenio duenio);

    Task Actualizar(Duenio duenio);

    Task Eliminar(Duenio duenio);
}