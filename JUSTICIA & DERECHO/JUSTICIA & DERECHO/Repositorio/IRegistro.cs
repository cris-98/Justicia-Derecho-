using JUSTICIA___DERECHO.Models;

namespace JUSTICIA___DERECHO.Repositorio
{
    public interface IRegistro : ICrud<Registro>
    {
        IEnumerable<Registro> BuscarPorAbogado(string abogado);

        IEnumerable<Registro> CasosProximosVencer(int dias = 15);

        Registro? ObtenerConDetalles(int id);
        string CambiarEstado(int id, string nuevoEstado, string usuario);

        IEnumerable<Registro> BuscarConFiltros(
            string? numeroCaso = null,
            string? abogado = null,
            string? estado = null,
            string? dependencia = null,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null
        );

        IEnumerable<Registro> CasosActivos();
    }
}
