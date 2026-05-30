using VeterinariaApi.Logica;
using VeterinariaApi.Logica.DTOs;

namespace VeterinariaApi.Endpoints;

public static class TipoAnimalEndpoints
{
    public static void MapTipoAnimalEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/tiposanimales", async (ITipoAnimalLogica logica) =>
        {
            return Results.Ok(await logica.ObtenerTodos());
        });

        app.MapPost("/tiposanimales", async (
            TipoAnimalCreateDto dto,
            ITipoAnimalLogica logica) =>
        {
            var id = await logica.Crear(dto);

            return Results.Created($"/tiposanimales/{id}", new
            {
                id
            });
        });

        app.MapPut("/tiposanimales/{id}", async (
            int id,
            TipoAnimalCreateDto dto,
            ITipoAnimalLogica logica) =>
        {
            var actualizado = await logica.Actualizar(id, dto);

            return actualizado
                ? Results.Ok()
                : Results.NotFound();
        });

        app.MapDelete("/tiposanimales/{id}", async (
            int id,
            ITipoAnimalLogica logica) =>
        {
            var eliminado = await logica.Eliminar(id);

            return eliminado
                ? Results.Ok()
                : Results.NotFound();
        });
    }
}