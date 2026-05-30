using VeterinariaApi.Entidades;
using VeterinariaApi.Logica.DTOs;
using VeterinariaApi.Repositorios;

namespace VeterinariaApi.Logica;

public class DuenioLogica : IDuenioLogica
{
    private readonly IDuenioRepository _repo;

    public DuenioLogica(IDuenioRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<DuenioDto>> ObtenerTodos()
    {
        var duenios = await _repo.ObtenerTodos();

        return duenios.Select(d => new DuenioDto(
            d.Id,
            d.Dni,
            d.Nombre,
            d.Apellido
        ));
    }

    public async Task<DuenioDto?> ObtenerPorId(int id)
    {
        var d = await _repo.ObtenerPorId(id);

        if (d == null)
            return null;

        return new DuenioDto(
            d.Id,
            d.Dni,
            d.Nombre,
            d.Apellido
        );
    }

    public async Task<int> Crear(DuenioCreateDto dto)
    {
        var duenio = new Duenio
        {
            Dni = dto.Dni,
            Nombre = dto.Nombre,
            Apellido = dto.Apellido
        };

        await _repo.Agregar(duenio);

        return duenio.Id;
    }

    public async Task<bool> Actualizar(int id, DuenioCreateDto dto)
    {
        var duenio = await _repo.ObtenerPorId(id);

        if (duenio == null)
            return false;

        duenio.Dni = dto.Dni;
        duenio.Nombre = dto.Nombre;
        duenio.Apellido = dto.Apellido;

        await _repo.Actualizar(duenio);

        return true;
    }

    public async Task<bool> Eliminar(int id)
    {
        var duenio = await _repo.ObtenerPorId(id);

        if (duenio == null)
            return false;

        await _repo.Eliminar(duenio);

        return true;
    }
}