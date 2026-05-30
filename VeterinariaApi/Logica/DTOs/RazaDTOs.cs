namespace VeterinariaApi.Logica.DTOs;

public record RazaDto(
    int Id,
    string Nombre
);

public record RazaCreateDto(
    string Nombre
);