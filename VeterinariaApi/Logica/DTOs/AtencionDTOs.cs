namespace VeterinariaApi.Logica.DTOs;

public record AtencionDto(
    int Id,
    int AnimalId,
    string Motivo,
    int IdTratamiento,
    int IdMedicamento,
    DateTime Fecha
);

public record AtencionCreateDto(
    int AnimalId,
    string Motivo,
    int IdTratamiento,
    int IdMedicamento,
    DateTime Fecha
);