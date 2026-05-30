namespace VeterinariaApi.Logica.DTOs;

public record TratamientoDto(
    int Id,
    string Nombre
);

public record TratamientoCreateDto(
    string Nombre
);