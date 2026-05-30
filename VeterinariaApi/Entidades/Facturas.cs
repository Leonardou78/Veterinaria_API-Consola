namespace VeterinariaApi.Entidades;      
public class Facturas
{
    public int Id { get; set; }
    public string Descripcion { get; set; }
    public decimal Total { get; set; }
    public DateTime Fecha { get; set; }
}
