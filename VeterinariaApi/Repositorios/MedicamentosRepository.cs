using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Datos;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;

public class MedicamentosRepository : IMedicamentosRepository
{
    private readonly AppDbContext _db;

    public MedicamentosRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Medicamento>> ObtenerTodos()
    {
        return await _db.Medicamentos.ToListAsync();
    }

    public async Task<Medicamento?> ObtenerPorId(int id)
    {
        return await _db.Medicamentos.FindAsync(id);
    }

    public async Task Agregar(Medicamento medicamento)
    {
        _db.Medicamentos.Add(medicamento);
        await _db.SaveChangesAsync();
    }

    public async Task Actualizar(Medicamento medicamento)
    {
        _db.Medicamentos.Update(medicamento);
        await _db.SaveChangesAsync();
    }

    public async Task Eliminar(Medicamento medicamento  )
    {
        _db.Medicamentos.Remove(medicamento);
        await _db.SaveChangesAsync();
    }
}