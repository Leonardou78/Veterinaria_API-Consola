namespace VeterinariaApi.Entidades;

public class Atencion
{
    public int Id { get; set; }

    public int AnimalId { get; set; }

    public string Motivo { get; set; } = string.Empty;

    public int IdTratamiento { get; set; }

    public int IdMedicamento { get; set; }

    public DateTime Fecha { get; set; }

    // Relaciones
    public Animal? Animal { get; set; }

    public Tratamiento? Tratamiento { get; set; }

    public Medicamento? Medicamento { get; set; }
}