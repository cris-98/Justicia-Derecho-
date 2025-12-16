using JUSTICIA___DERECHO.Models;
using JUSTICIA___DERECHO.Repositorio;
using Microsoft.Data.SqlClient;
using System.Data;

namespace JUSTICIA___DERECHO.DAO
{
    public class AlertaDAO : IAlerta
    {
        private readonly string cadena;

        public AlertaDAO(IConfiguration configuration)
        {
            cadena = configuration.GetConnectionString("JusticiaDB") ?? "";
        }

        // =============================================
        // AGREGAR ALERTA
        // =============================================
        public string Agregar(Alerta entity)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = @"
                        INSERT INTO Alertas (IdRegistro, TipoAlerta, Mensaje, UsuarioDestino)
                        VALUES (@IdRegistro, @TipoAlerta, @Mensaje, @UsuarioDestino)";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@IdRegistro", entity.IdRegistro);
                        cmd.Parameters.AddWithValue("@TipoAlerta", entity.TipoAlerta);
                        cmd.Parameters.AddWithValue("@Mensaje", entity.Mensaje);
                        cmd.Parameters.AddWithValue("@UsuarioDestino", entity.UsuarioDestino);

                        cn.Open();
                        cmd.ExecuteNonQuery();
                        mensaje = "✅ Alerta creada";
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = $"❌ Error: {ex.Message}";
            }
            return mensaje;
        }

        // =============================================
        // ACTUALIZAR ALERTA
        // =============================================
        public string Actualizar(Alerta entity)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = @"
                        UPDATE Alertas 
                        SET Mensaje = @Mensaje, Leida = @Leida
                        WHERE IdAlerta = @IdAlerta";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@IdAlerta", entity.IdAlerta);
                        cmd.Parameters.AddWithValue("@Mensaje", entity.Mensaje);
                        cmd.Parameters.AddWithValue("@Leida", entity.Leida);

                        cn.Open();
                        cmd.ExecuteNonQuery();
                        mensaje = "✅ Alerta actualizada";
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = $"❌ Error: {ex.Message}";
            }
            return mensaje;
        }

        // =============================================
        // ELIMINAR ALERTA
        // =============================================
        public string Eliminar(int id)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = "DELETE FROM Alertas WHERE IdAlerta = @IdAlerta";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@IdAlerta", id);
                        cn.Open();
                        cmd.ExecuteNonQuery();
                        mensaje = "✅ Alerta eliminada";
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = $"❌ Error: {ex.Message}";
            }
            return mensaje;
        }

        // =============================================
        // BUSCAR POR ID
        // =============================================
        public Alerta? Buscar(int id)
        {
            Alerta? alerta = null;
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = "SELECT * FROM Alertas WHERE IdAlerta = @IdAlerta";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@IdAlerta", id);
                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                alerta = MapearAlerta(dr);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }
            return alerta;
        }

        // =============================================
        // LISTAR TODAS
        // =============================================
        public IEnumerable<Alerta> Listado()
        {
            List<Alerta> alertas = new List<Alerta>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = "SELECT * FROM Alertas ORDER BY FechaAlerta DESC";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                alertas.Add(MapearAlerta(dr));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía
            }
            return alertas;
        }

        // =============================================
        // LISTAR POR ABOGADO
        // =============================================
        public IEnumerable<Alerta> ListadoPorAbogado(string abogado, bool soloNoLeidas = true)
        {
            List<Alerta> alertas = new List<Alerta>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ObtenerAlertasAbogado", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Abogado", abogado);

                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                var alerta = new Alerta
                                {
                                    IdAlerta = Convert.ToInt32(dr["IdAlerta"]),
                                    TipoAlerta = dr["TipoAlerta"].ToString() ?? "",
                                    Mensaje = dr["Mensaje"].ToString() ?? "",
                                    FechaAlerta = Convert.ToDateTime(dr["FechaAlerta"]),
                                    Leida = Convert.ToBoolean(dr["Leida"]),
                                    NumeroCaso = dr["NumeroCaso"].ToString(),
                                    Patrocinado = dr["Patrocinado"].ToString(),
                                    FechaVencimiento = dr["FechaVencimiento"] != DBNull.Value
                                        ? Convert.ToDateTime(dr["FechaVencimiento"])
                                        : null,
                                    Estado = dr["Estado"].ToString()
                                };

                                if (!soloNoLeidas || !alerta.Leida)
                                {
                                    alertas.Add(alerta);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía
            }
            return alertas;
        }

        // =============================================
        // MARCAR COMO LEÍDA
        // =============================================
        public string MarcarComoLeida(int id)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_MarcarAlertaLeida", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdAlerta", id);

                        cn.Open();
                        cmd.ExecuteNonQuery();
                        mensaje = "✅ Alerta marcada como leída";
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = $"❌ Error: {ex.Message}";
            }
            return mensaje;
        }

        // =============================================
        // MARCAR TODAS COMO LEÍDAS
        // =============================================
        public string MarcarTodasComoLeidas(string abogado)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = @"
                        UPDATE Alertas 
                        SET Leida = 1 
                        WHERE UsuarioDestino = @Abogado AND Leida = 0";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@Abogado", abogado);
                        cn.Open();
                        int filasAfectadas = cmd.ExecuteNonQuery();
                        mensaje = $"✅ {filasAfectadas} alerta(s) marcadas como leídas";
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = $"❌ Error: {ex.Message}";
            }
            return mensaje;
        }

        // =============================================
        // CONTAR PENDIENTES
        // =============================================
        public int ContarPendientes(string abogado)
        {
            int contador = 0;
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = @"
                        SELECT COUNT(*) 
                        FROM Alertas 
                        WHERE UsuarioDestino = @Abogado AND Leida = 0";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@Abogado", abogado);
                        cn.Open();
                        contador = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception)
            {
                return 0;
            }
            return contador;
        }

        // =============================================
        // GENERAR ALERTAS AUTOMÁTICAS
        // =============================================
        public string GenerarAlertasAutomaticas()
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GenerarAlertasAutomaticas", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cn.Open();
                        cmd.ExecuteNonQuery();
                        mensaje = "✅ Alertas automáticas generadas";
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = $"❌ Error: {ex.Message}";
            }
            return mensaje;
        }

        // =============================================
        // MAPEAR DataReader a Objeto
        // =============================================
        private Alerta MapearAlerta(SqlDataReader dr)
        {
            return new Alerta
            {
                IdAlerta = Convert.ToInt32(dr["IdAlerta"]),
                IdRegistro = Convert.ToInt32(dr["IdRegistro"]),
                TipoAlerta = dr["TipoAlerta"].ToString() ?? "",
                Mensaje = dr["Mensaje"].ToString() ?? "",
                FechaAlerta = Convert.ToDateTime(dr["FechaAlerta"]),
                Leida = Convert.ToBoolean(dr["Leida"]),
                UsuarioDestino = dr["UsuarioDestino"].ToString() ?? ""
            };
        }
    }
}
