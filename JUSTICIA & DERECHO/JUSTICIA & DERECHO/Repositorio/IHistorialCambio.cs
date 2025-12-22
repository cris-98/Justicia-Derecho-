using JUSTICIA___DERECHO.Models;

namespace JUSTICIA___DERECHO.Repositorio
{
    public interface IHistorialCambio
    {
        /// <summary>
        /// Listar todos los cambios registrados
        /// </summary>
        IEnumerable<HistorialCambio> Listado();

        /// <summary>
        /// Listar cambios de un caso específico
        /// </summary>
        IEnumerable<HistorialCambio> ListadoPorCaso(int idRegistro);

        /// <summary>
        /// Listar cambios realizados por un usuario
        /// </summary>
        IEnumerable<HistorialCambio> ListadoPorUsuario(string usuario);

        /// <summary>
        /// Buscar cambios con filtros
        /// </summary>
        IEnumerable<HistorialCambio> BuscarConFiltros(
            int? idRegistro = null,
            string? usuario = null,
            string? campoModificado = null,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null
        );

        /// <summary>
        /// Buscar un cambio por ID
        /// </summary>
        HistorialCambio? Buscar(int id);

        /// <summary>
        /// Eliminar un cambio (solo Admin)
        /// </summary>
        string Eliminar(int id);
    }
}
