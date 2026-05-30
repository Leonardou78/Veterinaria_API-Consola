using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Datos;
using VeterinariaApi.Logica;
using VeterinariaApi.Repositorios;
using VeterinariaApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddScoped<IFacturasRepository, Repository>();
builder.Services.AddScoped<IFacturaLogica, FacturasLogica>();

builder.Services.AddScoped<IAnimalesRepository, AnimalesRepository>();
builder.Services.AddScoped<IAnimalLogica, AnimalLogica>();

builder.Services.AddScoped<IDuenioRepository, DuenioRepository>();
builder.Services.AddScoped<IDuenioLogica, DuenioLogica>();

builder.Services.AddScoped<IAtencionRepository, AtencionesRepository>();
builder.Services.AddScoped<IAtencionesLogica, AtencionLogica>();

builder.Services.AddScoped<IRazaRepository, RazaRepository>();
builder.Services.AddScoped<IRazaLogica, RazaLogica>();

builder.Services.AddScoped<ITipoAnimalRepository, TipoAnimalRepository>();
builder.Services.AddScoped<ITipoAnimalLogica, TipoAnimalLogica>();

builder.Services.AddScoped<ITratamientoRepository, TratamientoRepository>();
builder.Services.AddScoped<ITratamientoLogica, TratamientoLogica>();

builder.Services.AddScoped<IMedicamentosRepository, MedicamentosRepository>();
builder.Services.AddScoped<IMedicamentoLogica, MedicamentoLogica>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference();
    app.MapOpenApi();
}

app.MapFacturaEndpoints();

app.MapAnimalEndpoints();

app.MapDuenioEndpoints();

app.MapAtencionEndpoints();

app.MapRazaEndpoints();

app.MapTipoAnimalEndpoints();

app.MapTratamientoEndpoints();

app.MapMedicamentoEndpoints();

app.UseHttpsRedirection();

app.Run();