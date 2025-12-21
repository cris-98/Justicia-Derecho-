using JUSTICIA___DERECHO.Models;

namespace JUSTICIA___DERECHO.Repositorio
{
    public interface IUsuario
    {
        // Autenticación
        Usuario? ValidarCredenciales(string usuario, string password);

        // CRUD Básico
        string RegistrarUsuario(Usuario u);
        string Actualizar(Usuario u);
        string Eliminar(int id);
        Usuario? Buscar(int idUsuario);

        // Consultas
        IEnumerable<Usuario> ListarTodos();
        IEnumerable<Usuario> ListarActivos();
        Usuario? BuscarPorEmail(string email);

        // Operaciones especiales
        string CambiarPassword(int id, string actual, string nueva);
        string CambiarEstadoUsuario(int id, bool activo);
        void ActualizarUltimoAcceso(int id);
    }
}
