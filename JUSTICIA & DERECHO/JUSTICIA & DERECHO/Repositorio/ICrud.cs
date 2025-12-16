namespace JUSTICIA___DERECHO.Repositorio
{
    public interface ICrud<T> where T : class
    {
        string Agregar(T entity);
        string Actualizar(T entity);
        string Eliminar(int id);
        T? Buscar(int id);
        IEnumerable<T> Listado();
    }
}
