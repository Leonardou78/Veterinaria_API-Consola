namespace VeterinariaApi.Entidades;

public class Animal
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public int IdRaza { get; set; }

    public int Edad { get; set; }

    public string Sexo { get; set; } = string.Empty;

    public int DuenioId { get; set; }

    public int IdTipoAnimal { get; set; }

    // Relaciones
    public Duenio? Duenio { get; set; }

    public Raza? Raza { get; set; }

    public TipoAnimal? TipoAnimal { get; set; }

    public ICollection<Atencion> Atenciones { get; set; } = new List<Atencion>();
}