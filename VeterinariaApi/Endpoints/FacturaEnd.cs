using VeterinariaApi.Logica;
using VeterinariaApi.Logica.DTOs;
using VeterinariaApi.Entidades; 


namespace VeterinariaApi.Endpoints;

public static class FacturaEndpoints
{
    public static void MapFacturaEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/facturas", async (IFacturaLogica logica) =>
        {
            var facturas = await logica.GetFacturasAsync();
            return Results.Ok(facturas);
        });
    }
}