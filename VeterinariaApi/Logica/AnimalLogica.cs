using VeterinariaApi.Entidades;
using VeterinariaApi.Logica.DTOs;
using VeterinariaApi.Repositorios;

namespace VeterinariaApi.Logica;

public class AnimalLogica : IAnimalLogica
{
    private readonly IAnimalesRepository _repo;

    public AnimalLogica(IAnimalesRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<AnimalDto>> ObtenerTodos()
    {
        var animales = await _repo.ObtenerTodos();

        return animales.Select(a => new AnimalDto(
            a.Id,
            a.Nombre,
            a.IdRaza,
            a.Edad,
            a.Sexo,
            a.DuenioId,
            a.IdTipoAnimal
        ));
    }

    public async Task<AnimalDto?> ObtenerPorId(int id)
    {
        var a = await _repo.ObtenerPorId(id);

        if (a == null)
            return null;

        return new AnimalDto(
            a.Id,
            a.Nombre,
            a.IdRaza,
            a.Edad,
            a.Sexo,
            a.DuenioId,
            a.IdTipoAnimal
        );
    }

    public async Task<int> Crear(AnimalCreateDto dto)
    {
        var animal = new Animal
        {
            Nombre = dto.Nombre,
            IdRaza = dto.IdRaza,
            Edad = dto.Edad,
            Sexo = dto.Sexo,
            DuenioId = dto.DuenioId,
            IdTipoAnimal = dto.IdTipoAnimal
        };

        await _repo.Agregar(animal);

        return animal.Id;
    }

    public async Task<bool> Actualizar(int id, AnimalCreateDto dto)
    {
        var animal = await _repo.ObtenerPorId(id);

        if (animal == null)
            return false;

        animal.Nombre = dto.Nombre;
        animal.IdRaza = dto.IdRaza;
        animal.Edad = dto.Edad;
        animal.Sexo = dto.Sexo;
        animal.DuenioId = dto.DuenioId;
        animal.IdTipoAnimal = dto.IdTipoAnimal;

        await _repo.Actualizar(animal);

        return true;
    }

    public async Task<bool> Eliminar(int id)
    {
        var animal = await _repo.ObtenerPorId(id);

        if (animal == null)
            return false;

        await _repo.Eliminar(animal);

        return true;
    }
}