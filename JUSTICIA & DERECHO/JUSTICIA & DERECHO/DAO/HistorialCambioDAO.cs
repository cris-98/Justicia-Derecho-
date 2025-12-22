using JUSTICIA___DERECHO.Models;
using JUSTICIA___DERECHO.Repositorio;
using Microsoft.Data.SqlClient;
using System.Data;

namespace JUSTICIA___DERECHO.DAO
{
    public class HistorialCambioDAO : IHistorialCambio
    {
        private readonly string cadena;

        public HistorialCambioDAO(IConfiguration configuration)
        {
            cadena = configuration.GetConnectionString("cn") ?? "";
        }

        // =============================================
        // LISTAR TODOS LOS CAMBIOS
        // =============================================
        public IEnumerable<HistorialCambio> Listado()
        {
            List<HistorialCambio> historial = new List<HistorialCambio>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ListarHistorial", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                historial.Add(MapearHistorial(dr));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía
            }
            return historial;
        }

        // =============================================
        // LISTAR CAMBIOS POR CASO
        // =============================================
        public IEnumerable<HistorialCambio> ListadoPorCaso(int idRegistro)
        {
            List<HistorialCambio> historial = new List<HistorialCambio>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ListarHistorialPorCaso", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdRegistro", idRegistro);
                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                historial.Add(MapearHistorial(dr));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía
            }
            return historial;
        }

        // =============================================
        // LISTAR CAMBIOS POR USUARIO
        // =============================================
        public IEnumerable<HistorialCambio> ListadoPorUsuario(string usuario)
        {
            List<HistorialCambio> historial = new List<HistorialCambio>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ListarHistorialPorUsuario", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Usuario", usuario);
                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                historial.Add(MapearHistorial(dr));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía
            }
            return historial;
        }

        // =============================================
        // BUSCAR CON FILTROS
        // =============================================
        public IEnumerable<HistorialCambio> BuscarConFiltros(
            int? idRegistro = null,
            string? usuario = null,
            string? campoModificado = null,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null)
        {
            List<HistorialCambio> historial = new List<HistorialCambio>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_BuscarHistorial", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdRegistro", idRegistro ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Usuario", usuario ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@CampoModificado", campoModificado ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@FechaDesde", fechaDesde ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@FechaHasta", fechaHasta ?? (object)DBNull.Value);

                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                historial.Add(MapearHistorial(dr));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía
            }
            return historial;
        }

        // =============================================
        // BUSCAR POR ID
        // =============================================
        public HistorialCambio? Buscar(int id)
        {
            HistorialCambio? historial = null;
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_BuscarHistorialPorId", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdHistorial", id);
                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                historial = MapearHistorial(dr);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }
            return historial;
        }

        // =============================================
        // ELIMINAR CAMBIO (Solo Admin)
        // =============================================
        public string Eliminar(int id)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_EliminarHistorial", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdHistorial", id);
                        cn.Open();
                        int filasAfectadas = cmd.ExecuteNonQuery();
                        mensaje = filasAfectadas > 0
                            ? "✅ Registro de historial eliminado"
                            : "⚠️ No se encontró el registro";
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = $"❌ Error al eliminar: {ex.Message}";
            }
            return mensaje;
        }

        // =============================================
        // MAPEAR DataReader a Objeto
        // =============================================
        private HistorialCambio MapearHistorial(SqlDataReader dr)
        {
            return new HistorialCambio
            {
                IdHistorial = Convert.ToInt32(dr["IdHistorial"]),
                IdRegistro = Convert.ToInt32(dr["IdRegistro"]),
                CampoModificado = dr["CampoModificado"].ToString() ?? "",
                ValorAnterior = dr["ValorAnterior"].ToString(),
                ValorNuevo = dr["ValorNuevo"].ToString(),
                UsuarioModificacion = dr["UsuarioModificacion"].ToString() ?? "",
                FechaModificacion = Convert.ToDateTime(dr["FechaModificacion"]),

                // Datos adicionales si existen (desde JOIN)
                NumeroCaso = dr.GetColumnExists("NumeroCaso") ? dr["NumeroCaso"].ToString() : null,
                Patrocinado = dr.GetColumnExists("Patrocinado") ? dr["Patrocinado"].ToString() : null,
                Abogado = dr.GetColumnExists("Abogado") ? dr["Abogado"].ToString() : null
            };
        }
    }

    // Extensión para verificar si existe una columna
    public static class SqlDataReaderExtensions
    {
        public static bool GetColumnExists(this SqlDataReader reader, string columnName)
        {
            try
            {
                return reader.GetOrdinal(columnName) >= 0;
            }
            catch (IndexOutOfRangeException)
            {
                return false;
            }
        }
    }
}
