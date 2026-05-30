using VeterinariaApi.Entidades;
using VeterinariaApi.Logica.DTOs;
using VeterinariaApi.Repositorios;

namespace VeterinariaApi.Logica;

public class TratamientoLogica : ITratamientoLogica
{
    private readonly ITratamientoRepository _repo;

    public TratamientoLogica(ITratamientoRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<TratamientoDto>> ObtenerTodos()
    {
        var tratamientos = await _repo.ObtenerTodos();

        return tratamientos.Select(t => new TratamientoDto(
            t.Id,
            t.Nombre
        ));
    }

    public async Task<TratamientoDto?> ObtenerPorId(int id)
    {
        var t = await _repo.ObtenerPorId(id);

        if (t == null)
            return null;

        return new TratamientoDto(
            t.Id,
            t.Nombre
        );
    }

    public async Task<int> Crear(TratamientoCreateDto dto)
    {
        var tratamiento = new Tratamiento
        {
            Nombre = dto.Nombre
        };

        await _repo.Agregar(tratamiento);

        return tratamiento.Id;
    }

    public async Task<bool> Actualizar(int id, TratamientoCreateDto dto)
    {
        var tratamiento = await _repo.ObtenerPorId(id);

        if (tratamiento == null)
            return false;

        tratamiento.Nombre = dto.Nombre;

        await _repo.Actualizar(tratamiento);

        return true;
    }

    public async Task<bool> Eliminar(int id)
    {
        var tratamiento = await _repo.ObtenerPorId(id);

        if (tratamiento == null)
            return false;

        await _repo.Eliminar(tratamiento);

        return true;
    }
}