namespace VeterinariaApi.Logica.DTOs;

public record TipoAnimalDto(
    int Id,
    string Nombre
);

public record TipoAnimalCreateDto(
    string Nombre
);