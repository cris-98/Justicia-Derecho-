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

        public Usuario? ValidarCredenciales(string usuario, string password)
        {
            Usuario? user = null;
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
            return user;
        }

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

                    SqlParameter outId = new SqlParameter("@IdUsuario", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outId);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    int result = (int)outId.Value;

                    if (result == -1) return "❌ El nombre de usuario ya existe.";
                    if (result == -2) return "❌ El email ya está registrado.";

                    return "✅ Usuario registrado exitosamente.";
                }
            }
            catch (Exception ex) { return "❌ Error: " + ex.Message; }
        }

        public string Actualizar(Usuario u)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_ActualizarUsuario", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", u.IdUsuario);
                    cmd.Parameters.AddWithValue("@NombreCompleto", u.NombreCompleto);
                    cmd.Parameters.AddWithValue("@Email", u.Email);
                    cmd.Parameters.AddWithValue("@Rol", u.Rol);
                    cn.Open();
                    int filas = cmd.ExecuteNonQuery();
                    return filas > 0 ? "✅ Perfil actualizado." : "❌ No se pudo actualizar.";
                }
            }
            catch (Exception ex) { return "❌ Error: " + ex.Message; }
        }

        public string CambiarPassword(int id, string actual, string nueva)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_CambiarPassword", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", id);
                    cmd.Parameters.AddWithValue("@PasswordActual", actual);
                    cmd.Parameters.AddWithValue("@PasswordNueva", nueva);
                    cn.Open();
                    int result = (int)cmd.ExecuteScalar();
                    return result == -1 ? "❌ La contraseña actual es incorrecta." : "✅ Contraseña cambiada.";
                }
            }
            catch (Exception ex) { return "❌ Error: " + ex.Message; }
        }

        public Usuario? Buscar(int idUsuario)
        {
            Usuario? user = null;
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
                        user = new Usuario
                        {
                            IdUsuario = (int)dr["IdUsuario"],
                            UsuarioLogin = dr["Usuario"].ToString()!,
                            NombreCompleto = dr["NombreCompleto"].ToString()!,
                            Email = dr["Email"].ToString()!,
                            Rol = dr["Rol"].ToString()!,
                            Activo = (bool)dr["Activo"]
                        };
                    }
                }
            }
            return user;
        }

        public IEnumerable<Usuario> ListarTodos()
        {
            List<Usuario> lista = new List<Usuario>();
            // Implementar similar a Buscar usando sp_ListarUsuarios si es necesario
            return lista;
        }
    }
}
