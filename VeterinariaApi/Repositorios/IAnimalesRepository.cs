using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;

public interface IAnimalesRepository
{
    Task<IEnumerable<Animal>> ObtenerTodos();

    Task<Animal?> ObtenerPorId(int id);

    Task Agregar(Animal animal);

    Task Actualizar(Animal animal);

    Task Eliminar(Animal animal);
}