using VeterinariaApi.Repositorios;  
using VeterinariaApi.Logica.DTOs;
using VeterinariaApi.Entidades;
 



namespace VeterinariaApi.Logica;

public class FacturasLogica : IFacturaLogica  
{
    private readonly IFacturasRepository _facturasRepositorio;

    public FacturasLogica(IFacturasRepository facturasRepositorio)
    {
        _facturasRepositorio = facturasRepositorio;
    }

    public Task<IEnumerable<Facturas>> GetFacturasAsync()
    {
        return _facturasRepositorio.GetFacturasAsync();
    }
}

