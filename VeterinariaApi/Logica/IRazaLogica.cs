using VeterinariaApi.Logica.DTOs;

namespace VeterinariaApi.Logica;

public interface IRazaLogica
{
    Task<IEnumerable<RazaDto>> ObtenerTodos();

    Task<RazaDto?> ObtenerPorId(int id);

    Task<int> Crear(RazaCreateDto dto);

    Task<bool> Actualizar(int id, RazaCreateDto dto);

    Task<bool> Eliminar(int id);
}