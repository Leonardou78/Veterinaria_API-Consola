using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;
public interface IMedicamentosRepository
{
    Task<IEnumerable<Medicamento>> ObtenerTodos();

    Task<Medicamento?> ObtenerPorId(int id);

    Task Agregar(Medicamento medicamento);

    Task Actualizar(Medicamento medicamento);

    Task Eliminar(Medicamento medicamento);
}