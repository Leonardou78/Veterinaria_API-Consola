using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Datos;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;
public class Repository : IFacturasRepository
{
    private readonly AppDbContext _context;

    public Repository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Facturas>> ObtenerTodos()
    {
        return await _context.Facturas.ToListAsync();
    }

    public async Task Agregar(Facturas facturas)
    {
        _context.Facturas.Add(facturas);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Facturas>> GetFacturasAsync()
    {
        return await _context.Facturas.ToListAsync();
    }
}