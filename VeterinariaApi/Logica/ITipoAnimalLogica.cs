using VeterinariaApi.Logica.DTOs;

namespace VeterinariaApi.Logica;

public interface ITipoAnimalLogica  
{
    Task<IEnumerable<TipoAnimalDto>> ObtenerTodos();

    Task<TipoAnimalDto?> ObtenerPorId(int id);

    Task<int> Crear(TipoAnimalCreateDto dto);

    Task<bool> Actualizar(int id, TipoAnimalCreateDto dto);

    Task<bool> Eliminar(int id);
}