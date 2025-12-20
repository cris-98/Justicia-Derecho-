using JUSTICIA___DERECHO.Models;
using JUSTICIA___DERECHO.Repositorio;
using Microsoft.Data.SqlClient;
using System.Data;

namespace JUSTICIA___DERECHO.DAO
{
    public class DocumentoDAO : IDocumento
    {
        private readonly string cadena;

        public DocumentoDAO(IConfiguration configuration)
        {
            cadena = configuration.GetConnectionString("cn") ?? "";
        }

        // =============================================
        // AGREGAR DOCUMENTO
        // =============================================
        public string Agregar(DocumentoAdjunto entity)
        {
            return AgregarDocumento(
                entity.IdRegistro,
                entity.NombreArchivo,
                entity.RutaArchivo,
                entity.TipoDocumento,
                entity.UsuarioCarga
            );
        }

        // =============================================
        // AGREGAR DOCUMENTO (Método específico)
        // =============================================
        public string AgregarDocumento(int idRegistro, string nombreArchivo, string rutaArchivo, string tipoDocumento, string usuario)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_AgregarDocumento", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdRegistro", idRegistro);
                        cmd.Parameters.AddWithValue("@NombreArchivo", nombreArchivo);
                        cmd.Parameters.AddWithValue("@RutaArchivo", rutaArchivo);
                        cmd.Parameters.AddWithValue("@TipoDocumento", tipoDocumento);
                        cmd.Parameters.AddWithValue("@UsuarioCarga", usuario);

                        cn.Open();
                        cmd.ExecuteNonQuery();
                        mensaje = "✅ Documento agregado exitosamente";
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = $"❌ Error al agregar documento: {ex.Message}";
            }
            return mensaje;
        }

        // =============================================
        // ACTUALIZAR DOCUMENTO - AHORA USA SP
        // =============================================
        public string Actualizar(DocumentoAdjunto entity)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ActualizarDocumento", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdDocumento", entity.IdDocumento);
                        cmd.Parameters.AddWithValue("@NombreArchivo", entity.NombreArchivo);
                        cmd.Parameters.AddWithValue("@RutaArchivo", entity.RutaArchivo);
                        cmd.Parameters.AddWithValue("@TipoDocumento", entity.TipoDocumento);

                        cn.Open();
                        int filasAfectadas = cmd.ExecuteNonQuery();
                        mensaje = filasAfectadas > 0
                            ? "✅ Documento actualizado"
                            : "⚠️ No se encontró el documento";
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
        // ELIMINAR DOCUMENTO - AHORA USA SP
        // =============================================
        public string Eliminar(int id)
        {
            string mensaje = "";
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_EliminarDocumento", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdDocumento", id);

                        cn.Open();
                        int filasAfectadas = cmd.ExecuteNonQuery();
                        mensaje = filasAfectadas > 0
                            ? "✅ Documento eliminado"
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
        // BUSCAR POR ID - AHORA USA SP
        // =============================================
        public DocumentoAdjunto? Buscar(int id)
        {
            DocumentoAdjunto? documento = null;
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_BuscarDocumento", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdDocumento", id);

                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                documento = MapearDocumento(dr);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }
            return documento;
        }

        // =============================================
        // LISTAR TODOS - AHORA USA SP
        // =============================================
        public IEnumerable<DocumentoAdjunto> Listado()
        {
            List<DocumentoAdjunto> documentos = new List<DocumentoAdjunto>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ListarDocumentos", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                documentos.Add(MapearDocumento(dr));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía
            }
            return documentos;
        }

        // =============================================
        // LISTAR POR CASO - AHORA USA SP
        // =============================================
        public IEnumerable<DocumentoAdjunto> ListadoPorCaso(int idRegistro)
        {
            List<DocumentoAdjunto> documentos = new List<DocumentoAdjunto>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ListarDocumentosPorCaso", cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IdRegistro", idRegistro);

                        cn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                documentos.Add(MapearDocumento(dr));
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía
            }
            return documentos;
        }

        // =============================================
        // MAPEAR DataReader a Objeto
        // =============================================
        private DocumentoAdjunto MapearDocumento(SqlDataReader dr)
        {
            return new DocumentoAdjunto
            {
                IdDocumento = Convert.ToInt32(dr["IdDocumento"]),
                IdRegistro = Convert.ToInt32(dr["IdRegistro"]),
                NombreArchivo = dr["NombreArchivo"].ToString() ?? "",
                RutaArchivo = dr["RutaArchivo"].ToString() ?? "",
                TipoDocumento = dr["TipoDocumento"].ToString() ?? "",
                TamanoBytes = Convert.ToInt64(dr["TamanoBytes"]),
                FechaCarga = Convert.ToDateTime(dr["FechaCarga"]),
                UsuarioCarga = dr["UsuarioCarga"].ToString() ?? ""
            };
        }
    }
}