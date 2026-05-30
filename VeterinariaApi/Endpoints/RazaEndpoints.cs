using VeterinariaApi.Logica;
using VeterinariaApi.Logica.DTOs;

namespace VeterinariaApi.Endpoints;

public static class RazaEndpoints
{
    public static void MapRazaEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/razas", async (IRazaLogica logica) =>
        {
            return Results.Ok(await logica.ObtenerTodos());
        });

        app.MapPost("/razas", async (
            RazaCreateDto dto,
            IRazaLogica logica) =>
        {
            var id = await logica.Crear(dto);

            return Results.Created($"/razas/{id}", new
            {
                id
            });
        });

        app.MapPut("/razas/{id}", async (
            int id,
            RazaCreateDto dto,
            IRazaLogica logica) =>
        {
            var actualizado = await logica.Actualizar(id, dto);

            return actualizado
                ? Results.Ok()
                : Results.NotFound();
        });

        app.MapDelete("/razas/{id}", async (
            int id,
            IRazaLogica logica) =>
        {
            var eliminado = await logica.Eliminar(id);

            return eliminado
                ? Results.Ok()
                : Results.NotFound();
        });
    }
}