using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Datos;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;

public interface IFacturasRepository {
    Task<IEnumerable<Facturas>> ObtenerTodos();
    Task Agregar(Facturas facturas);
    Task<IEnumerable<Facturas>> GetFacturasAsync();
}