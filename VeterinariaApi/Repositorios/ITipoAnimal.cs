using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;
public interface ITipoAnimalRepository
{
    Task<IEnumerable<TipoAnimal>> ObtenerTodos();

    Task<TipoAnimal?> ObtenerPorId(int id);

    Task Agregar(TipoAnimal tipoAnimal);

    Task Actualizar(TipoAnimal tipoAnimal);

    Task Eliminar(TipoAnimal tipoAnimal);
}