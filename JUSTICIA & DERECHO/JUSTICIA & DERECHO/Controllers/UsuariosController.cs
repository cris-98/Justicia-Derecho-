using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using JUSTICIA___DERECHO.Models;
using JUSTICIA___DERECHO.Repositorio;

namespace JUSTICIA___DERECHO.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly IUsuario _usuario;
        private readonly ILogger<UsuariosController> _logger;

        public UsuariosController(
            IUsuario usuario,
            ILogger<UsuariosController> logger)
        {
            _usuario = usuario;
            _logger = logger;
        }

        // =============================================
        // GET: /Usuarios/Index
        // Lista todos los usuarios (SOLO ADMIN)
        // =============================================
        public IActionResult Index()
        {
            try
            {
                // Verificar autenticación
                var usuario = HttpContext.Session.GetString("Usuario");
                var rol = HttpContext.Session.GetString("Rol");

                if (string.IsNullOrEmpty(usuario) || rol != "Admin")
                {
                    TempData["Error"] = "No tiene permisos para acceder a esta sección";
                    return RedirectToAction("Index", "Home");
                }

                var usuarios = _usuario.ListarTodos();

                // ✅ CORRECCIÓN: Enviar datos al ViewBag para que el Layout los use
                ViewBag.Usuario = HttpContext.Session.GetString("NombreCompleto");
                ViewBag.Rol = rol;

                return View(usuarios);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar usuarios");
                TempData["Error"] = "Error al cargar los usuarios";
                return View(new List<Usuario>());
            }
        }

        // =============================================
        // GET: /Usuarios/Create
        // =============================================
        public IActionResult Create()
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                var rol = HttpContext.Session.GetString("Rol");

                if (string.IsNullOrEmpty(usuario) || rol != "Admin")
                {
                    TempData["Error"] = "No tiene permisos";
                    return RedirectToAction("Index", "Home");
                }

                ViewBag.Usuario = HttpContext.Session.GetString("NombreCompleto");
                ViewBag.Rol = rol;

                PrepararDropdowns();
                return View(new Usuario());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar formulario");
                return RedirectToAction("Index");
            }
        }

        // =============================================
        // POST: /Usuarios/Create
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Usuario model)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                var rol = HttpContext.Session.GetString("Rol");

                if (string.IsNullOrEmpty(usuario) || rol != "Admin")
                {
                    TempData["Error"] = "No tiene permisos";
                    return RedirectToAction("Index", "Home");
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.Usuario = HttpContext.Session.GetString("NombreCompleto");
                    ViewBag.Rol = rol;
                    PrepararDropdowns(model);
                    return View(model);
                }

                // Validar que las contraseñas coincidan
                if (model.Password != model.ConfirmarPassword)
                {
                    ModelState.AddModelError("ConfirmarPassword", "Las contraseñas no coinciden");
                    ViewBag.Usuario = HttpContext.Session.GetString("NombreCompleto");
                    ViewBag.Rol = rol;
                    PrepararDropdowns(model);
                    return View(model);
                }

                string mensaje = _usuario.RegistrarUsuario(model);

                if (mensaje.Contains("✅"))
                {
                    TempData["Success"] = mensaje;
                    return RedirectToAction("Index");
                }

                TempData["Error"] = mensaje;
                ViewBag.Usuario = HttpContext.Session.GetString("NombreCompleto");
                ViewBag.Rol = rol;
                PrepararDropdowns(model);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear usuario");
                TempData["Error"] = "Error al registrar el usuario";
                ViewBag.Usuario = HttpContext.Session.GetString("NombreCompleto");
                ViewBag.Rol = HttpContext.Session.GetString("Rol");
                PrepararDropdowns(model);
                return View(model);
            }
        }

        // =============================================
        // GET: /Usuarios/Edit/5
        // =============================================
        public IActionResult Edit(int id)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                var rol = HttpContext.Session.GetString("Rol");

                if (string.IsNullOrEmpty(usuario) || rol != "Admin")
                {
                    TempData["Error"] = "No tiene permisos";
                    return RedirectToAction("Index", "Home");
                }

                var user = _usuario.Buscar(id);
                if (user == null)
                {
                    TempData["Error"] = "Usuario no encontrado";
                    return RedirectToAction("Index");
                }

                ViewBag.Usuario = HttpContext.Session.GetString("NombreCompleto");
                ViewBag.Rol = rol;

                PrepararDropdowns(user);
                return View(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar usuario");
                return RedirectToAction("Index");
            }
        }

        // =============================================
        // POST: /Usuarios/Edit/5
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Usuario model)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                var rol = HttpContext.Session.GetString("Rol");

                if (string.IsNullOrEmpty(usuario) || rol != "Admin")
                {
                    TempData["Error"] = "No tiene permisos";
                    return RedirectToAction("Index", "Home");
                }

                if (id != model.IdUsuario)
                {
                    TempData["Error"] = "ID no coincide";
                    return RedirectToAction("Index");
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.Usuario = HttpContext.Session.GetString("NombreCompleto");
                    ViewBag.Rol = rol;
                    PrepararDropdowns(model);
                    return View(model);
                }

                string mensaje = _usuario.Actualizar(model);

                if (mensaje.Contains("✅"))
                {
                    TempData["Success"] = mensaje;
                    return RedirectToAction("Index");
                }

                TempData["Error"] = mensaje;
                ViewBag.Usuario = HttpContext.Session.GetString("NombreCompleto");
                ViewBag.Rol = rol;
                PrepararDropdowns(model);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar usuario");
                TempData["Error"] = "Error al actualizar el usuario";
                ViewBag.Usuario = HttpContext.Session.GetString("NombreCompleto");
                ViewBag.Rol = HttpContext.Session.GetString("Rol");
                PrepararDropdowns(model);
                return View(model);
            }
        }

        // =============================================
        // POST: /Usuarios/CambiarEstado (AJAX)
        // =============================================
        [HttpPost]
        public IActionResult CambiarEstado(int id, bool activo)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                var rol = HttpContext.Session.GetString("Rol");

                if (string.IsNullOrEmpty(usuario) || rol != "Admin")
                {
                    return Json(new { success = false, message = "No autorizado" });
                }

                string mensaje = _usuario.CambiarEstadoUsuario(id, activo);

                return Json(new
                {
                    success = mensaje.Contains("✅"),
                    message = mensaje
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cambiar estado");
                return Json(new { success = false, message = "Error interno" });
            }
        }

        // =============================================
        // GET: /Usuarios/CambiarPassword/5
        // =============================================
        public IActionResult CambiarPassword(int? id)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                var rol = HttpContext.Session.GetString("Rol");
                var idUsuarioSesion = HttpContext.Session.GetInt32("IdUsuario");

                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }

                // Si no es admin, solo puede cambiar su propia contraseña
                if (rol != "Admin" && id.HasValue && id.Value != idUsuarioSesion)
                {
                    TempData["Error"] = "No tiene permisos";
                    return RedirectToAction("Index", "Home");
                }

                // Si no se proporciona ID, usar el de la sesión
                int idUsuario = id ?? idUsuarioSesion ?? 0;

                if (idUsuario == 0)
                {
                    TempData["Error"] = "ID de usuario no válido";
                    return RedirectToAction("Index", "Home");
                }

                var user = _usuario.Buscar(idUsuario);
                if (user == null)
                {
                    TempData["Error"] = "Usuario no encontrado";
                    return RedirectToAction("Index", "Home");
                }

                ViewBag.Usuario = HttpContext.Session.GetString("NombreCompleto");
                ViewBag.Rol = rol;
                ViewBag.NombreUsuario = user.NombreCompleto;
                ViewBag.IdUsuario = idUsuario;

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar cambio de contraseña");
                return RedirectToAction("Index", "Home");
            }
        }

        // =============================================
        // POST: /Usuarios/CambiarPassword
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarPassword(int idUsuario, string passwordActual, string passwordNueva, string confirmarPassword)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                var rol = HttpContext.Session.GetString("Rol");
                var idUsuarioSesion = HttpContext.Session.GetInt32("IdUsuario");

                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }

                // Validar permisos
                if (rol != "Admin" && idUsuario != idUsuarioSesion)
                {
                    TempData["Error"] = "No tiene permisos";
                    return RedirectToAction("Index", "Home");
                }

                // Validar que las nuevas contraseñas coincidan
                if (passwordNueva != confirmarPassword)
                {
                    TempData["Error"] = "Las contraseñas nuevas no coinciden";
                    return RedirectToAction("CambiarPassword", new { id = idUsuario });
                }

                string mensaje = _usuario.CambiarPassword(idUsuario, passwordActual, passwordNueva);

                if (mensaje.Contains("✅"))
                {
                    TempData["Success"] = mensaje;

                    // Si es admin cambiando otro usuario, volver a lista
                    if (rol == "Admin" && idUsuario != idUsuarioSesion)
                    {
                        return RedirectToAction("Index");
                    }

                    // Si es el propio usuario, volver al home
                    return RedirectToAction("Index", "Home");
                }

                TempData["Error"] = mensaje;
                return RedirectToAction("CambiarPassword", new { id = idUsuario });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cambiar contraseña");
                TempData["Error"] = "Error al cambiar la contraseña";
                return RedirectToAction("CambiarPassword", new { id = idUsuario });
            }
        }

        // =============================================
        // GET: /Usuarios/MiPerfil
        // =============================================
        public IActionResult MiPerfil()
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                var idUsuario = HttpContext.Session.GetInt32("IdUsuario");

                if (string.IsNullOrEmpty(usuario) || !idUsuario.HasValue)
                {
                    return RedirectToAction("Login", "Account");
                }

                var user = _usuario.Buscar(idUsuario.Value);
                if (user == null)
                {
                    TempData["Error"] = "Usuario no encontrado";
                    return RedirectToAction("Index", "Home");
                }

                ViewBag.Usuario = HttpContext.Session.GetString("NombreCompleto");
                ViewBag.Rol = HttpContext.Session.GetString("Rol");
                ViewBag.EsPropietario = true;

                return View(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar perfil");
                return RedirectToAction("Index", "Home");
            }
        }

        // =============================================
        // POST: /Usuarios/ActualizarPerfil
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ActualizarPerfil(Usuario model)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                var idUsuario = HttpContext.Session.GetInt32("IdUsuario");

                if (string.IsNullOrEmpty(usuario) || !idUsuario.HasValue)
                {
                    return RedirectToAction("Login", "Account");
                }

                if (model.IdUsuario != idUsuario.Value)
                {
                    TempData["Error"] = "No autorizado";
                    return RedirectToAction("MiPerfil");
                }

                string mensaje = _usuario.Actualizar(model);

                if (mensaje.Contains("✅"))
                {
                    // Actualizar datos de sesión
                    HttpContext.Session.SetString("NombreCompleto", model.NombreCompleto);
                    HttpContext.Session.SetString("Email", model.Email);

                    TempData["Success"] = mensaje;
                }
                else
                {
                    TempData["Error"] = mensaje;
                }

                return RedirectToAction("MiPerfil");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar perfil");
                TempData["Error"] = "Error al actualizar el perfil";
                return RedirectToAction("MiPerfil");
            }
        }

        // =============================================
        // MÉTODOS AUXILIARES
        // =============================================
        private void PrepararDropdowns(Usuario? model = null)
        {
            ViewBag.Roles = new SelectList(new[] { "Admin", "Abogado", "Usuario" }, model?.Rol);
        }
    }
}