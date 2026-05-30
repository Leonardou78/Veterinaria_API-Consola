using VeterinariaApi.Entidades;
using VeterinariaApi.Logica.DTOs;
using VeterinariaApi.Repositorios;

namespace VeterinariaApi.Logica;

public class MedicamentoLogica : IMedicamentoLogica
{
    private readonly IMedicamentosRepository _repo;

    public MedicamentoLogica(IMedicamentosRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<MedicamentoDto>> ObtenerTodos()
    {
        var medicamentos = await _repo.ObtenerTodos();

        return medicamentos.Select(m => new MedicamentoDto(
            m.Id,
            m.Nombre
        ));
    }

    public async Task<MedicamentoDto?> ObtenerPorId(int id)
    {
        var m = await _repo.ObtenerPorId(id);

        if (m == null)
            return null;

        return new MedicamentoDto(
            m.Id,
            m.Nombre
        );
    }

    public async Task<int> Crear(MedicamentoCreateDto dto)
    {
        var medicamento = new Medicamento
        {
            Nombre = dto.Nombre
        };

        await _repo.Agregar(medicamento);

        return medicamento.Id;
    }

    public async Task<bool> Actualizar(int id, MedicamentoCreateDto dto)
    {
        var medicamento = await _repo.ObtenerPorId(id);

        if (medicamento == null)
            return false;

        medicamento.Nombre = dto.Nombre;

        await _repo.Actualizar(medicamento);

        return true;
    }

    public async Task<bool> Eliminar(int id)
    {
        var medicamento = await _repo.ObtenerPorId(id);

        if (medicamento == null)
            return false;

        await _repo.Eliminar(medicamento);

        return true;
    }
}