using JUSTICIA___DERECHO.Models;
using JUSTICIA___DERECHO.Repositorio;
using Microsoft.Data.SqlClient;
using System.Data;

namespace JUSTICIA___DERECHO.DAO
{
    public class RegistroDAO : IRegistro
    {
        // Cadena de conexión desde appsettings.json
        private readonly string cadena;

        public RegistroDAO(IConfiguration configuration)
        {
            cadena = configuration.GetConnectionString("JusticiaDB") ?? "";
        }

        // =============================================
        // AGREGAR NUEVO CASO
        // =============================================
        public string Agregar(Registro entity)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_RegistrarCaso", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Abogado", entity.Abogado);
                        cmd.Parameters.AddWithValue("@Patrocinado", entity.Patrocinado);
                        cmd.Parameters.AddWithValue("@NumeroCaso", entity.NumeroCaso);
                        cmd.Parameters.AddWithValue("@FechaIngreso", entity.FechaIngreso);
                        cmd.Parameters.AddWithValue("@FechaVencimiento", entity.FechaVencimiento);
                        cmd.Parameters.AddWithValue("@TipoCaso", entity.TipoCaso);
                        cmd.Parameters.AddWithValue("@Dependencia", entity.Dependencia);
                        cmd.Parameters.AddWithValue("@OpcionLlenado", entity.OpcionLlenado ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@UsuarioRegistro", entity.UsuarioRegistro);

                        // Parámetro de salida para obtener el ID generado
                        SqlParameter paramIdRegistro = new SqlParameter("@IdRegistro", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(paramIdRegistro);

                        cn.Open();
                        cmd.ExecuteNonQuery();

                        int idGenerado = Convert.ToInt32(paramIdRegistro.Value);
                        mensaje = $"✅ Caso registrado exitosamente con ID: {idGenerado}";
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = $"❌ Error al registrar caso: {ex.Message}";
            }
            return mensaje;
        }

        // =============================================
        // ACTUALIZAR CASO
        // =============================================
        public string Actualizar(Registro entity)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = @"
                        UPDATE Registros 
                        SET Abogado = @Abogado,
                            Patrocinado = @Patrocinado,
                            FechaIngreso = @FechaIngreso,
                            FechaVencimiento = @FechaVencimiento,
                            TipoCaso = @TipoCaso,
                            Dependencia = @Dependencia,
                            OpcionLlenado = @OpcionLlenado,
                            FechaActualizacion = GETDATE()
                        WHERE IdRegistro = @IdRegistro";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@IdRegistro", entity.IdRegistro);
                        cmd.Parameters.AddWithValue("@Abogado", entity.Abogado);
                        cmd.Parameters.AddWithValue("@Patrocinado", entity.Patrocinado);
                        cmd.Parameters.AddWithValue("@FechaIngreso", entity.FechaIngreso);
                        cmd.Parameters.AddWithValue("@FechaVencimiento", entity.FechaVencimiento);
                        cmd.Parameters.AddWithValue("@TipoCaso", entity.TipoCaso);
                        cmd.Parameters.AddWithValue("@Dependencia", entity.Dependencia);
                        cmd.Parameters.AddWithValue("@OpcionLlenado", entity.OpcionLlenado ?? (object)DBNull.Value);

                        cn.Open();
                        int filasAfectadas = cmd.ExecuteNonQuery();
                        mensaje = filasAfectadas > 0
                            ? "✅ Caso actualizado exitosamente"
                            : "⚠️ No se encontró el caso";
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = $"❌ Error al actualizar caso: {ex.Message}";
            }
            return mensaje;
        }

        // =============================================
        // ELIMINAR CASO
        // =============================================
        public string Eliminar(int id)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = "DELETE FROM Registros WHERE IdRegistro = @IdRegistro";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@IdRegistro", id);
                        cn.Open();
                        int filasAfectadas = cmd.ExecuteNonQuery();
                        mensaje = filasAfectadas > 0
                            ? "✅ Caso eliminado exitosamente"
                            : "⚠️ No se encontró el caso";
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = $"❌ Error al eliminar caso: {ex.Message}";
            }
            return mensaje;
        }

        // =============================================
        // BUSCAR CASO POR ID
        // =============================================
        public Registro? Buscar(int id)
        {
            Registro? registro = null;
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = "SELECT * FROM Registros WHERE IdRegistro = @IdRegistro";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@IdRegistro", id);
                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                registro = MapearRegistro(dr);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }
            return registro;
        }

        // =============================================
        // LISTAR TODOS LOS CASOS
        // =============================================
        public IEnumerable<Registro> Listado()
        {
            List<Registro> registros = new List<Registro>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = @"
                        SELECT * FROM Registros 
                        ORDER BY FechaRegistro DESC";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                registros.Add(MapearRegistro(dr));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía en caso de error
            }
            return registros;
        }

        // =============================================
        // BUSCAR POR ABOGADO
        // =============================================
        public IEnumerable<Registro> BuscarPorAbogado(string abogado)
        {
            List<Registro> registros = new List<Registro>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = @"
                        SELECT * FROM Registros 
                        WHERE Abogado = @Abogado
                        ORDER BY FechaRegistro DESC";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@Abogado", abogado);
                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                registros.Add(MapearRegistro(dr));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía
            }
            return registros;
        }

        // =============================================
        // CASOS PRÓXIMOS A VENCER
        // =============================================
        public IEnumerable<Registro> CasosProximosVencer(int dias = 7)
        {
            List<Registro> registros = new List<Registro>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_CasosProximosVencer", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DiasLimite", dias);

                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                registros.Add(MapearRegistro(dr));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía
            }
            return registros;
        }

        // =============================================
        // OBTENER CON DETALLES (incluye seguimientos y documentos)
        // =============================================
        public Registro? ObtenerConDetalles(int id)
        {
            Registro? registro = null;
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ObtenerDetalleCaso", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdRegistro", id);

                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            // Primer ResultSet: Datos del caso
                            if (dr.Read())
                            {
                                registro = MapearRegistro(dr);
                                registro.Seguimientos = new List<Seguimiento>();
                                registro.Documentos = new List<DocumentoAdjunto>();
                            }

                            // Segundo ResultSet: Seguimientos
                            if (registro != null && dr.NextResult())
                            {
                                while (dr.Read())
                                {
                                    registro.Seguimientos.Add(new Seguimiento
                                    {
                                        IdSeguimiento = Convert.ToInt32(dr["IdSeguimiento"]),
                                        IdRegistro = Convert.ToInt32(dr["IdRegistro"]),
                                        NumeroSeguimiento = Convert.ToInt32(dr["NumeroSeguimiento"]),
                                        FechaSeguimiento = Convert.ToDateTime(dr["FechaSeguimiento"]),
                                        TipoMovimiento = dr["TipoMovimiento"].ToString() ?? "",
                                        Descripcion = dr["Descripcion"].ToString(),
                                        UsuarioRegistro = dr["UsuarioRegistro"].ToString() ?? ""
                                    });
                                }
                            }

                            // Tercer ResultSet: Documentos
                            if (registro != null && dr.NextResult())
                            {
                                while (dr.Read())
                                {
                                    registro.Documentos.Add(new DocumentoAdjunto
                                    {
                                        IdDocumento = Convert.ToInt32(dr["IdDocumento"]),
                                        IdRegistro = Convert.ToInt32(dr["IdRegistro"]),
                                        NombreArchivo = dr["NombreArchivo"].ToString() ?? "",
                                        RutaArchivo = dr["RutaArchivo"].ToString() ?? "",
                                        TipoDocumento = dr["TipoDocumento"].ToString() ?? "",
                                        FechaCarga = Convert.ToDateTime(dr["FechaCarga"]),
                                        UsuarioCarga = dr["UsuarioCarga"].ToString() ?? ""
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }
            return registro;
        }

        // =============================================
        // CAMBIAR ESTADO
        // =============================================
        public string CambiarEstado(int id, string nuevoEstado, string usuario)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_CambiarEstadoCaso", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdRegistro", id);
                        cmd.Parameters.AddWithValue("@NuevoEstado", nuevoEstado);
                        cmd.Parameters.AddWithValue("@UsuarioModificacion", usuario);

                        cn.Open();
                        cmd.ExecuteNonQuery();
                        mensaje = $"✅ Estado cambiado a: {nuevoEstado}";
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = $"❌ Error al cambiar estado: {ex.Message}";
            }
            return mensaje;
        }

        // =============================================
        // BUSCAR CON FILTROS
        // =============================================
        public IEnumerable<Registro> BuscarConFiltros(
            string? numeroCaso = null,
            string? abogado = null,
            string? estado = null,
            string? dependencia = null,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null)
        {
            List<Registro> registros = new List<Registro>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_BuscarCasos", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@NumeroCaso", numeroCaso ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Abogado", abogado ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Estado", estado ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Dependencia", dependencia ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@FechaDesde", fechaDesde ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@FechaHasta", fechaHasta ?? (object)DBNull.Value);

                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                registros.Add(MapearRegistro(dr));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía
            }
            return registros;
        }

        // =============================================
        // CASOS ACTIVOS
        // =============================================
        public IEnumerable<Registro> CasosActivos()
        {
            List<Registro> registros = new List<Registro>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    string query = @"
                        SELECT * FROM vw_CasosActivos
                        ORDER BY DiasRestantes ASC";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                registros.Add(MapearRegistro(dr));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía
            }
            return registros;
        }

        // =============================================
        // MÉTODO AUXILIAR: MAPEAR DataReader a Objeto
        // =============================================
        private Registro MapearRegistro(SqlDataReader dr)
        {
            return new Registro
            {
                IdRegistro = Convert.ToInt32(dr["IdRegistro"]),
                Abogado = dr["Abogado"].ToString() ?? "",
                Patrocinado = dr["Patrocinado"].ToString() ?? "",
                NumeroCaso = dr["NumeroCaso"].ToString() ?? "",
                FechaIngreso = Convert.ToDateTime(dr["FechaIngreso"]),
                FechaVencimiento = Convert.ToDateTime(dr["FechaVencimiento"]),
                TipoCaso = dr["TipoCaso"].ToString() ?? "",
                Dependencia = dr["Dependencia"].ToString() ?? "",
                OpcionLlenado = dr["OpcionLlenado"].ToString(),
                Estado = dr["Estado"].ToString() ?? "",
                UsuarioRegistro = dr["UsuarioRegistro"].ToString() ?? "",
                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                FechaActualizacion = dr["FechaActualizacion"] != DBNull.Value
                    ? Convert.ToDateTime(dr["FechaActualizacion"])
                    : null
            };
        }
    }
}
