using JUSTICIA___DERECHO.Models;
using JUSTICIA___DERECHO.Repositorio;
using Microsoft.Data.SqlClient;
using System.Data;

namespace JUSTICIA___DERECHO.DAO
{
    public class SeguimientoDAO : ISeguimiento
    {
        private readonly string cadena;

        public SeguimientoDAO(IConfiguration configuration)
        {
            cadena = configuration.GetConnectionString("JusticiaDB") ?? "";
        }

        // =============================================
        // AGREGAR SEGUIMIENTO
        // =============================================
        public string Agregar(Seguimiento entity)
        {
            return AgregarSeguimiento(
                entity.IdRegistro,
                entity.TipoMovimiento,
                entity.Descripcion ?? "",
                entity.UsuarioRegistro
            );
        }

        // =============================================
        // AGREGAR SEGUIMIENTO (Método específico)
        // =============================================
        public string AgregarSeguimiento(int idRegistro, string tipoMovimiento, string descripcion, string usuario)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_AgregarSeguimiento", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdRegistro", idRegistro);
                        cmd.Parameters.AddWithValue("@TipoMovimiento", tipoMovimiento);
                        cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                        cmd.Parameters.AddWithValue("@UsuarioRegistro", usuario);

                        cn.Open();
                        cmd.ExecuteNonQuery();
                        mensaje = "✅ Seguimiento agregado exitosamente";
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = $"❌ Error al agregar seguimiento: {ex.Message}";
            }
            return mensaje;
        }

        // =============================================
        // ACTUALIZAR SEGUIMIENTO
        // =============================================
        public string Actualizar(Seguimiento entity)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = @"
                        UPDATE Seguimientos 
                        SET TipoMovimiento = @TipoMovimiento,
                            Descripcion = @Descripcion
                        WHERE IdSeguimiento = @IdSeguimiento";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@IdSeguimiento", entity.IdSeguimiento);
                        cmd.Parameters.AddWithValue("@TipoMovimiento", entity.TipoMovimiento);
                        cmd.Parameters.AddWithValue("@Descripcion", entity.Descripcion ?? (object)DBNull.Value);

                        cn.Open();
                        int filasAfectadas = cmd.ExecuteNonQuery();
                        mensaje = filasAfectadas > 0
                            ? "✅ Seguimiento actualizado"
                            : "⚠️ No se encontró el seguimiento";
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = $"❌ Error al actualizar: {ex.Message}";
            }
            return mensaje;
        }

        // =============================================
        // ELIMINAR SEGUIMIENTO
        // =============================================
        public string Eliminar(int id)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = "DELETE FROM Seguimientos WHERE IdSeguimiento = @IdSeguimiento";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@IdSeguimiento", id);
                        cn.Open();
                        int filasAfectadas = cmd.ExecuteNonQuery();
                        mensaje = filasAfectadas > 0
                            ? "✅ Seguimiento eliminado"
                            : "⚠️ No se encontró";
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
        // BUSCAR POR ID
        // =============================================
        public Seguimiento? Buscar(int id)
        {
            Seguimiento? seguimiento = null;
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = "SELECT * FROM Seguimientos WHERE IdSeguimiento = @IdSeguimiento";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@IdSeguimiento", id);
                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                seguimiento = MapearSeguimiento(dr);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }
            return seguimiento;
        }

        // =============================================
        // LISTAR TODOS
        // =============================================
        public IEnumerable<Seguimiento> Listado()
        {
            List<Seguimiento> seguimientos = new List<Seguimiento>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = "SELECT * FROM Seguimientos ORDER BY FechaSeguimiento DESC";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                seguimientos.Add(MapearSeguimiento(dr));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía
            }
            return seguimientos;
        }

        // =============================================
        // LISTAR POR CASO
        // =============================================
        public IEnumerable<Seguimiento> ListadoPorCaso(int idRegistro)
        {
            List<Seguimiento> seguimientos = new List<Seguimiento>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = @"
                        SELECT * FROM Seguimientos 
                        WHERE IdRegistro = @IdRegistro 
                        ORDER BY NumeroSeguimiento DESC";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@IdRegistro", idRegistro);
                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                seguimientos.Add(MapearSeguimiento(dr));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía
            }
            return seguimientos;
        }

        // =============================================
        // MAPEAR DataReader a Objeto
        // =============================================
        private Seguimiento MapearSeguimiento(SqlDataReader dr)
        {
            return new Seguimiento
            {
                IdSeguimiento = Convert.ToInt32(dr["IdSeguimiento"]),
                IdRegistro = Convert.ToInt32(dr["IdRegistro"]),
                NumeroSeguimiento = Convert.ToInt32(dr["NumeroSeguimiento"]),
                FechaSeguimiento = Convert.ToDateTime(dr["FechaSeguimiento"]),
                TipoMovimiento = dr["TipoMovimiento"].ToString() ?? "",
                Descripcion = dr["Descripcion"].ToString(),
                UsuarioRegistro = dr["UsuarioRegistro"].ToString() ?? ""
            };
        }
    }
}
