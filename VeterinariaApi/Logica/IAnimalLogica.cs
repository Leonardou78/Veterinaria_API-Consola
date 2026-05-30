using VeterinariaApi.Logica.DTOs;

namespace VeterinariaApi.Logica;

public interface IAnimalLogica
{
    Task<IEnumerable<AnimalDto>> ObtenerTodos();

    Task<AnimalDto?> ObtenerPorId(int id);

    Task<int> Crear(AnimalCreateDto dto);

    Task<bool> Actualizar(int id, AnimalCreateDto dto);

    Task<bool> Eliminar(int id);
}