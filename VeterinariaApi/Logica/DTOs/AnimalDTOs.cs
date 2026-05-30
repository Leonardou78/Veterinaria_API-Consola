namespace VeterinariaApi.Logica.DTOs;

public record AnimalDto(
    int Id,
    string Nombre,
    int IdRaza,
    int Edad,
    string Sexo,
    int DuenioId,
    int IdTipoAnimal
);

public record AnimalCreateDto(
    string Nombre,
    int IdRaza,
    int Edad,
    string Sexo,
    int DuenioId,
    int IdTipoAnimal
);