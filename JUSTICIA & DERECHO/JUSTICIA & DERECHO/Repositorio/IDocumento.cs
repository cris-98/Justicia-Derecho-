using JUSTICIA___DERECHO.Models;

namespace JUSTICIA___DERECHO.Repositorio
{
    public interface IDocumento : ICrud<DocumentoAdjunto>
    {
        IEnumerable<DocumentoAdjunto> ListadoPorCaso(int idRegistro);
        string AgregarDocumento(int idRegistro, string nombreArchivo, string rutaArchivo, string tipoDocumento, string usuario);
    }
}
