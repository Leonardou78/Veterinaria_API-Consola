using VeterinariaApi.Logica;
using VeterinariaApi.Logica.DTOs;

namespace VeterinariaApi.Endpoints;

public static class AnimalEndpoints
{
    public static void MapAnimalEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/animales", async (IAnimalLogica logica) =>
        {
            return Results.Ok(await logica.ObtenerTodos());
        });

        app.MapGet("/animales/{id}", async (int id, IAnimalLogica logica) =>
        {
            var animal = await logica.ObtenerPorId(id);

            return animal is null
                ? Results.NotFound()
                : Results.Ok(animal);
        });

        app.MapPost("/animales", async (
            AnimalCreateDto dto,
            IAnimalLogica logica) =>
        {
            var id = await logica.Crear(dto);

            return Results.Created($"/animales/{id}",
                new
                {
                    id,
                    mensaje = "Animal creado correctamente"
                });
        });

        app.MapPut("/animales/{id}", async (
            int id,
            AnimalCreateDto dto,
            IAnimalLogica logica) =>
        {
            var actualizado = await logica.Actualizar(id, dto);

            return actualizado
                ? Results.Ok(new
                {
                    mensaje = "Animal actualizado correctamente"
                })
                : Results.NotFound();
        });

        app.MapDelete("/animales/{id}", async (
            int id,
            IAnimalLogica logica) =>
        {
            var eliminado = await logica.Eliminar(id);

            return eliminado
                ? Results.Ok()
                : Results.NotFound();
        });
    }
}