
using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Datos; 
public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Facturas> Facturas { get; set; }
    public DbSet<Animal> Animales => Set<Animal>();

    public DbSet<Duenio> Duenios => Set<Duenio>();

    public DbSet<Atencion> Atenciones => Set<Atencion>();

    public DbSet<Raza> Razas => Set<Raza>();

    public DbSet<TipoAnimal> TiposAnimales => Set<TipoAnimal>();

    public DbSet<Tratamiento> Tratamientos => Set<Tratamiento>();

    public DbSet<Medicamento> Medicamentos => Set<Medicamento>();
}