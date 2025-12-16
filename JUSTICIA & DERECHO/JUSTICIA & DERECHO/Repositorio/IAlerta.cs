using JUSTICIA___DERECHO.Models;

namespace JUSTICIA___DERECHO.Repositorio
{
    public interface IAlerta : ICrud<Alerta>
    {
        IEnumerable<Alerta> ListadoPorAbogado(string abogado, bool soloNoLeidas = true);
        string MarcarComoLeida(int id);

        string MarcarTodasComoLeidas(string abogado);
        int ContarPendientes(string abogado);

        string GenerarAlertasAutomaticas();
    }
}
