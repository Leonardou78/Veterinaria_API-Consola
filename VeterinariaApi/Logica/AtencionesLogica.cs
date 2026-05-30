using VeterinariaApi.Entidades;
using VeterinariaApi.Logica.DTOs;
using VeterinariaApi.Repositorios;

namespace VeterinariaApi.Logica;

public class AtencionLogica : IAtencionesLogica
{
    private readonly IAtencionRepository _repo;

    public AtencionLogica(IAtencionRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<AtencionDto>> ObtenerTodos()
    {
        var atenciones = await _repo.ObtenerTodos();

        return atenciones.Select(a => new AtencionDto(
            a.Id,
            a.AnimalId,
            a.Motivo,
            a.IdTratamiento,
            a.IdMedicamento,
            a.Fecha
        ));
    }

    public async Task<AtencionDto?> ObtenerPorId(int id)
    {
        var a = await _repo.ObtenerPorId(id);

        if (a == null)
            return null;

        return new AtencionDto(
            a.Id,
            a.AnimalId,
            a.Motivo,
            a.IdTratamiento,
            a.IdMedicamento,
            a.Fecha
        );
    }

    public async Task<int> Crear(AtencionCreateDto dto)
    {
        if (dto.Fecha > DateTime.Now)
            throw new Exception("La fecha no puede ser futura");

        if (dto.Fecha < DateTime.Now.AddDays(-30))
            throw new Exception("La fecha no puede ser mayor a 30 días");

        var atencion = new Atencion
        {
            AnimalId = dto.AnimalId,
            Motivo = dto.Motivo,
            IdTratamiento = dto.IdTratamiento,
            IdMedicamento = dto.IdMedicamento,
            Fecha = dto.Fecha
        };

        await _repo.Agregar(atencion);

        return atencion.Id;
    }

    public async Task<bool> Actualizar(int id, AtencionCreateDto dto)
    {
        var atencion = await _repo.ObtenerPorId(id);

        if (atencion == null)
            return false;

        if (dto.Fecha > DateTime.Now)
            throw new Exception("La fecha no puede ser futura");

        if (dto.Fecha < DateTime.Now.AddDays(-30))
            throw new Exception("La fecha no puede ser mayor a 30 días");

        atencion.AnimalId = dto.AnimalId;
        atencion.Motivo = dto.Motivo;
        atencion.IdTratamiento = dto.IdTratamiento;
        atencion.IdMedicamento = dto.IdMedicamento;
        atencion.Fecha = dto.Fecha;

        await _repo.Actualizar(atencion);

        return true;
    }

    public async Task<bool> Eliminar(int id)
    {
        var atencion = await _repo.ObtenerPorId(id);

        if (atencion == null)
            return false;

        await _repo.Eliminar(atencion);

        return true;
    }
}