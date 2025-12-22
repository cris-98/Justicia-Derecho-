using JUSTICIA___DERECHO.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using JUSTICIA___DERECHO.Repositorio;

namespace JUSTICIA___DERECHO.DAO
{
    public class UsuarioDAO : IUsuario
    {
        private readonly string _cadena;

        public UsuarioDAO(IConfiguration config)
        {
            _cadena = config.GetConnectionString("cn")!;
        }

        // =============================================
        // VALIDAR CREDENCIALES (LOGIN)
        // =============================================
        public Usuario? ValidarCredenciales(string usuario, string password)
        {
            Usuario? user = null;
            try
            {
                using (SqlConnection cn = new SqlConnection(_cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_ValidarCredenciales", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Usuario", usuario);
                    cmd.Parameters.AddWithValue("@Password", password);

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            user = new Usuario
                            {
                                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                UsuarioLogin = dr["Usuario"].ToString()!,
                                NombreCompleto = dr["NombreCompleto"].ToString()!,
                                Email = dr["Email"].ToString()!,
                                Rol = dr["Rol"].ToString()!,
                                Activo = Convert.ToBoolean(dr["Activo"])
                            };
                        }
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }
            return user;
        }

        // =============================================
        // REGISTRAR NUEVO USUARIO
        // =============================================
        public string RegistrarUsuario(Usuario u)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_RegistrarUsuario", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Usuario", u.UsuarioLogin);
                    cmd.Parameters.AddWithValue("@Password", u.Password);
                    cmd.Parameters.AddWithValue("@NombreCompleto", u.NombreCompleto);
                    cmd.Parameters.AddWithValue("@Email", u.Email);
                    cmd.Parameters.AddWithValue("@Rol", u.Rol);

                    SqlParameter outId = new SqlParameter("@IdUsuario", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outId);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    int result = (int)outId.Value;

                    if (result == -1) return "❌ El nombre de usuario ya existe";
                    if (result == -2) return "❌ El email ya está registrado";

                    return "✅ Usuario registrado exitosamente";
                }
            }
            catch (Exception ex)
            {
                return $"❌ Error: {ex.Message}";
            }
        }

        // =============================================
        // ACTUALIZAR USUARIO
        // =============================================
        public string Actualizar(Usuario u)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_ActualizarUsuario", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", u.IdUsuario);
                    cmd.Parameters.AddWithValue("@Usuario", u.UsuarioLogin);
                    cmd.Parameters.AddWithValue("@NombreCompleto", u.NombreCompleto);
                    cmd.Parameters.AddWithValue("@Email", u.Email);
                    cmd.Parameters.AddWithValue("@Rol", u.Rol);
                    cmd.Parameters.AddWithValue("@Activo", u.Activo);

                    cn.Open();
                    int result = (int)cmd.ExecuteScalar();

                    if (result == -1)
                        return "❌ El email ya está en uso por otro usuario";

                    return result > 0
                        ? "✅ Usuario actualizado exitosamente"
                        : "❌ No se pudo actualizar el usuario";
                }
            }
            catch (Exception ex)
            {
                return $"❌ Error: {ex.Message}";
            }
        }

        // =============================================
        // CAMBIAR CONTRASEÑA
        // =============================================
        public string CambiarPassword(int id, string actual, string nueva)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_cadena))
                using (SqlCommand cmd = new SqlCommand("sp_CambiarPassword", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", id);
                    cmd.Parameters.AddWithValue("@PasswordActual", actual);
                    cmd.Parameters.AddWithValue("@PasswordNueva", nueva);

                    // Parámetro para capturar el RETURN del stored procedure
                    var returnParam = new SqlParameter("@ReturnVal", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.ReturnValue
                    };
                    cmd.Parameters.Add(returnParam);

                    cn.Open();
                    cmd.ExecuteNonQuery();

                    int result = returnParam.Value != null && returnParam.Value != DBNull.Value
                        ? Convert.ToInt32(returnParam.Value)
                        : 0;

                    return result == -1
                        ? "❌ La contraseña actual es incorrecta"
                        : "✅ Contraseña actualizada exitosamente";
                }
            }
            catch (Exception ex)
            {
                return $"❌ Error: {ex.Message}";
            }
        }

        // =============================================
        // CAMBIAR ESTADO (ACTIVAR/DESACTIVAR)
        // =============================================
        public string CambiarEstadoUsuario(int id, bool activo)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_CambiarEstadoUsuario", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", id);
                    cmd.Parameters.AddWithValue("@Activo", activo);

                    cn.Open();
                    int filas = cmd.ExecuteNonQuery();

                    string estado = activo ? "activado" : "desactivado";
                    return filas > 0
                        ? $"✅ Usuario {estado} exitosamente"
                        : "❌ No se pudo cambiar el estado";
                }
            }
            catch (Exception ex)
            {
                return $"❌ Error: {ex.Message}";
            }
        }

        // =============================================
        // BUSCAR USUARIO POR ID
        // =============================================
        public Usuario? Buscar(int idUsuario)
        {
            Usuario? user = null;
            try
            {
                using (SqlConnection cn = new SqlConnection(_cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_BuscarUsuarioPorId", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            user = MapearUsuario(dr);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }
            return user;
        }

        // =============================================
        // BUSCAR POR EMAIL
        // =============================================
        public Usuario? BuscarPorEmail(string email)
        {
            Usuario? user = null;
            try
            {
                using (SqlConnection cn = new SqlConnection(_cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_BuscarUsuarioPorEmail", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Email", email);

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            user = MapearUsuario(dr);
                        }
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }
            return user;
        }

        // =============================================
        // LISTAR TODOS LOS USUARIOS
        // =============================================
        public IEnumerable<Usuario> ListarTodos()
        {
            List<Usuario> lista = new List<Usuario>();
            try
            {
                using (SqlConnection cn = new SqlConnection(_cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_ListarUsuarios", cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(MapearUsuario(dr));
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía
            }
            return lista;
        }

        // =============================================
        // LISTAR USUARIOS ACTIVOS
        // =============================================
        public IEnumerable<Usuario> ListarActivos()
        {
            List<Usuario> lista = new List<Usuario>();
            try
            {
                using (SqlConnection cn = new SqlConnection(_cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_ListarUsuariosActivos", cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(MapearUsuario(dr));
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Retornar lista vacía
            }
            return lista;
        }

        // =============================================
        // ELIMINAR USUARIO (Soft delete)
        // =============================================
        public string Eliminar(int id)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_EliminarUsuario", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", id);

                    cn.Open();
                    int filas = cmd.ExecuteNonQuery();

                    return filas > 0
                        ? "✅ Usuario desactivado exitosamente"
                        : "❌ No se pudo eliminar el usuario";
                }
            }
            catch (Exception ex)
            {
                return $"❌ Error: {ex.Message}";
            }
        }

        // =============================================
        // ACTUALIZAR ÚLTIMO ACCESO
        // =============================================
        public void ActualizarUltimoAcceso(int id)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_ActualizarUltimoAcceso", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", id);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                // Ignorar errores en actualización de último acceso
            }
        }

        // =============================================
        // MAPEAR DataReader A OBJETO
        // =============================================
        private Usuario MapearUsuario(SqlDataReader dr)
        {
            return new Usuario
            {
                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                UsuarioLogin = dr["Usuario"].ToString()!,
                NombreCompleto = dr["NombreCompleto"].ToString()!,
                Email = dr["Email"].ToString()!,
                Rol = dr["Rol"].ToString()!,
                Activo = Convert.ToBoolean(dr["Activo"]),
                FechaCreacion = dr["FechaCreacion"] != DBNull.Value
                    ? Convert.ToDateTime(dr["FechaCreacion"])
                    : DateTime.Now,
                UltimoAcceso = dr["UltimoAcceso"] != DBNull.Value
                    ? Convert.ToDateTime(dr["UltimoAcceso"])
                    : null
            };
        }
    }
}
