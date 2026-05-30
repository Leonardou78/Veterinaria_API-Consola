using VeterinariaApi.Logica;
using VeterinariaApi.Logica.DTOs;

namespace VeterinariaApi.Endpoints;

public static class TratamientoEndpoints
{
    public static void MapTratamientoEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/tratamientos", async (ITratamientoLogica logica) =>
        {
            return Results.Ok(await logica.ObtenerTodos());
        });

        app.MapPost("/tratamientos", async (
            TratamientoCreateDto dto,
            ITratamientoLogica logica) =>
        {
            var id = await logica.Crear(dto);

            return Results.Created($"/tratamientos/{id}", new
            {
                id
            });
        });

        app.MapPut("/tratamientos/{id}", async (
            int id,
            TratamientoCreateDto dto,
            ITratamientoLogica logica) =>
        {
            var actualizado = await logica.Actualizar(id, dto);

            return actualizado
                ? Results.Ok()
                : Results.NotFound();
        });

        app.MapDelete("/tratamientos/{id}", async (
            int id,
            ITratamientoLogica logica) =>
        {
            var eliminado = await logica.Eliminar(id);

            return eliminado
                ? Results.Ok()
                : Results.NotFound();
        });
    }
}