using JUSTICIA___DERECHO.Models;

namespace JUSTICIA___DERECHO.Repositorio
{
    public interface IUsuario
    {
        Usuario? ValidarCredenciales(string usuario, string password);
        string RegistrarUsuario(Usuario model);
        string Actualizar(Usuario model);
        string CambiarPassword(int idUsuario, string passwordActual, string passwordNueva);
        Usuario? Buscar(int idUsuario);
        IEnumerable<Usuario> ListarTodos();
    }
}
