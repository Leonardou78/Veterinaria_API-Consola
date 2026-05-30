using VeterinariaApi.Entidades;

namespace VeterinariaApi.Logica;
public interface IFacturaLogica
{
    Task<IEnumerable<Facturas>> GetFacturasAsync();

}   