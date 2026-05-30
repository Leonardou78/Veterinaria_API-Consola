using VeterinariaApi.Entidades;
using VeterinariaApi.Logica.DTOs;
using VeterinariaApi.Repositorios;

namespace VeterinariaApi.Logica;

public class TipoAnimalLogica : ITipoAnimalLogica 
{
    private readonly ITipoAnimalRepository _repo;

    public TipoAnimalLogica(ITipoAnimalRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<TipoAnimalDto>> ObtenerTodos()
    {
        var tipos = await _repo.ObtenerTodos();

        return tipos.Select(t => new TipoAnimalDto(
            t.Id,
            t.Nombre
        ));
    }

    public async Task<TipoAnimalDto?> ObtenerPorId(int id)
    {
        var t = await _repo.ObtenerPorId(id);

        if (t == null)
            return null;

        return new TipoAnimalDto(
            t.Id,
            t.Nombre
        );
    }

    public async Task<int> Crear(TipoAnimalCreateDto dto)
    {
        var tipo = new TipoAnimal
        {
            Nombre = dto.Nombre
        };

        await _repo.Agregar(tipo);

        return tipo.Id;
    }

    public async Task<bool> Actualizar(int id, TipoAnimalCreateDto dto)
    {
        var tipo = await _repo.ObtenerPorId(id);

        if (tipo == null)
            return false;

        tipo.Nombre = dto.Nombre;

        await _repo.Actualizar(tipo);

        return true;
    }

    public async Task<bool> Eliminar(int id)
    {
        var tipo = await _repo.ObtenerPorId(id);

        if (tipo == null)
            return false;

        await _repo.Eliminar(tipo);

        return true;
    }
}