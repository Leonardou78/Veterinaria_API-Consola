using VeterinariaApi.Entidades;
using VeterinariaApi.Logica.DTOs;
using VeterinariaApi.Repositorios;

namespace VeterinariaApi.Logica;

public class RazaLogica : IRazaLogica
{
    private readonly IRazaRepository _repo;

    public RazaLogica(IRazaRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<RazaDto>> ObtenerTodos()
    {
        var razas = await _repo.ObtenerTodos();

        return razas.Select(r => new RazaDto(
            r.Id,
            r.Nombre
        ));
    }

    public async Task<RazaDto?> ObtenerPorId(int id)
    {
        var r = await _repo.ObtenerPorId(id);

        if (r == null)
            return null;

        return new RazaDto(
            r.Id,
            r.Nombre
        );
    }

    public async Task<int> Crear(RazaCreateDto dto)
    {
        var raza = new Raza
        {
            Nombre = dto.Nombre
        };

        await _repo.Agregar(raza);

        return raza.Id;
    }

    public async Task<bool> Actualizar(int id, RazaCreateDto dto)
    {
        var raza = await _repo.ObtenerPorId(id);

        if (raza == null)
            return false;

        raza.Nombre = dto.Nombre;

        await _repo.Actualizar(raza);

        return true;
    }

    public async Task<bool> Eliminar(int id)
    {
        var raza = await _repo.ObtenerPorId(id);

        if (raza == null)
            return false;

        await _repo.Eliminar(raza);

        return true;
    }
}