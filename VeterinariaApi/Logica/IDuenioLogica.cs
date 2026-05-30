using VeterinariaApi.Logica.DTOs;

namespace VeterinariaApi.Logica;

public interface IDuenioLogica
{
    Task<IEnumerable<DuenioDto>> ObtenerTodos();

    Task<DuenioDto?> ObtenerPorId(int id);

    Task<int> Crear(DuenioCreateDto dto);

    Task<bool> Actualizar(int id, DuenioCreateDto dto);

    Task<bool> Eliminar(int id);
}