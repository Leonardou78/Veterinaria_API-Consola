using VeterinariaApi.Logica;
using VeterinariaApi.Logica.DTOs;

namespace VeterinariaApi.Endpoints;

public static class AtencionEndpoints
{
    public static void MapAtencionEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/atenciones", async (IAtencionesLogica logica) =>
        {
            return Results.Ok(await logica.ObtenerTodos());
        });

        app.MapGet("/atenciones/{id}", async (int id, IAtencionesLogica logica) =>
        {
            var atencion = await logica.ObtenerPorId(id);

            return atencion is null
                ? Results.NotFound()
                : Results.Ok(atencion);
        });

        app.MapPost("/atenciones", async (
            AtencionCreateDto dto,
            IAtencionesLogica logica) =>
        {
            var id = await logica.Crear(dto);

            return Results.Created($"/atenciones/{id}", new
            {
                id,
                mensaje = "Atención creada correctamente"
            });
        });

        app.MapPut("/atenciones/{id}", async (
            int id,
            AtencionCreateDto dto,
            IAtencionesLogica logica) =>
        {
            var actualizado = await logica.Actualizar(id, dto);

            return actualizado
                ? Results.Ok()
                : Results.NotFound();
        });

        app.MapDelete("/atenciones/{id}", async (
            int id,
            IAtencionesLogica logica) =>
        {
            var eliminado = await logica.Eliminar(id);

            return eliminado
                ? Results.Ok()
                : Results.NotFound();
        });
    }
}