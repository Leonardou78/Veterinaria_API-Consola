using VeterinariaApi.Logica.DTOs;

namespace VeterinariaApi.Logica;

public interface IAtencionesLogica
{
    Task<IEnumerable<AtencionDto>> ObtenerTodos();

    Task<AtencionDto?> ObtenerPorId(int id);

    Task<int> Crear(AtencionCreateDto dto);

    Task<bool> Actualizar(int id, AtencionCreateDto dto);

    Task<bool> Eliminar(int id);
}