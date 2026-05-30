using VeterinariaApi.Logica;
using VeterinariaApi.Logica.DTOs;

namespace VeterinariaApi.Endpoints;

public static class DuenioEndpoints
{
    public static void MapDuenioEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/duenios", async (IDuenioLogica logica) =>
        {
            return Results.Ok(await logica.ObtenerTodos());
        });

        app.MapGet("/duenios/{id}", async (int id, IDuenioLogica logica) =>
        {
            var duenio = await logica.ObtenerPorId(id);

            return duenio is null
                ? Results.NotFound()
                : Results.Ok(duenio);
        });

        app.MapPost("/duenios", async (
            DuenioCreateDto dto,
            IDuenioLogica logica) =>
        {
            var id = await logica.Crear(dto);

            return Results.Created($"/duenios/{id}", new
            {
                id,
                mensaje = "Dueño creado correctamente"
            });
        });

        app.MapPut("/duenios/{id}", async (
            int id,
            DuenioCreateDto dto,
            IDuenioLogica logica) =>
        {
            var actualizado = await logica.Actualizar(id, dto);

            return actualizado
                ? Results.Ok()
                : Results.NotFound();
        });

        app.MapDelete("/duenios/{id}", async (
            int id,
            IDuenioLogica logica) =>
        {
            var eliminado = await logica.Eliminar(id);

            return eliminado
                ? Results.Ok()
                : Results.NotFound();
        });
    }
}