using VeterinariaApi.Logica.DTOs;

namespace VeterinariaApi.Logica;

public interface ITratamientoLogica
{
    Task<IEnumerable<TratamientoDto>> ObtenerTodos();

    Task<TratamientoDto?> ObtenerPorId(int id);

    Task<int> Crear(TratamientoCreateDto dto);

    Task<bool> Actualizar(int id, TratamientoCreateDto dto);

    Task<bool> Eliminar(int id);
}