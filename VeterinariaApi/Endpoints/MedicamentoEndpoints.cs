using VeterinariaApi.Logica;
using VeterinariaApi.Logica.DTOs;

namespace VeterinariaApi.Endpoints;

public static class MedicamentoEndpoints
{
    public static void MapMedicamentoEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/medicamentos", async (IMedicamentoLogica logica) =>
        {
            return Results.Ok(await logica.ObtenerTodos());
        });

        app.MapPost("/medicamentos", async (
            MedicamentoCreateDto dto,
            IMedicamentoLogica logica) =>
        {
            var id = await logica.Crear(dto);

            return Results.Created($"/medicamentos/{id}", new
            {
                id
            });
        });

        app.MapPut("/medicamentos/{id}", async (
            int id,
            MedicamentoCreateDto dto,
            IMedicamentoLogica logica) =>
        {
            var actualizado = await logica.Actualizar(id, dto);

            return actualizado
                ? Results.Ok()
                : Results.NotFound();
        });

        app.MapDelete("/medicamentos/{id}", async (
            int id,
            IMedicamentoLogica logica) =>
        {
            var eliminado = await logica.Eliminar(id);

            return eliminado
                ? Results.Ok()
                : Results.NotFound();
        });
    }
}