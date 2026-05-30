namespace VeterinariaApi.Logica.DTOs;

public record MedicamentoDto(
    int Id,
    string Nombre
);

public record MedicamentoCreateDto(
    string Nombre
);