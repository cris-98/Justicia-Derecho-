using JUSTICIA___DERECHO.Models;

namespace JUSTICIA___DERECHO.Repositorio
{
    public interface ISeguimiento : ICrud<Seguimiento>
    {
        IEnumerable<Seguimiento> ListadoPorCaso(int idRegistro);
        string AgregarSeguimiento(int idRegistro, string tipoMovimiento, string descripcion, string usuario);
    }
}
