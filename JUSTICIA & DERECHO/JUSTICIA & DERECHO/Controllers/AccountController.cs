using JUSTICIA___DERECHO.Models;
using JUSTICIA___DERECHO.Repositorio;
using Microsoft.AspNetCore.Mvc;

namespace JUSTICIA___DERECHO.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUsuario _usuario;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            IUsuario usuario,
            ILogger<AccountController> logger)
        {
            _usuario = usuario;
            _logger = logger;
        }

        // =============================================
        // GET: /Account/Login
        // Muestra el formulario de login
        // =============================================
        [HttpGet]
        public IActionResult Login()
        {
            // Si ya está logueado, redirigir al inicio
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("Usuario")))
            {
                return RedirectToAction("Index", "Registros");
            }

            return View();
        }

        // =============================================
        // POST: /Account/Login
        // Procesa el login
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string usuario, string password)
        {
            try
            {
                // Validar campos vacíos
                if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(password))
                {
                    ViewBag.Error = "Usuario y contraseña son obligatorios";
                    return View();
                }

                // Validar credenciales
                var user = _usuario.ValidarCredenciales(usuario, password);

                if (user == null)
                {
                    ViewBag.Error = "Usuario o contraseña incorrectos";
                    _logger.LogWarning("Intento de login fallido para usuario: {Usuario}", usuario);
                    return View();
                }

                // Verificar si está activo
                if (!user.Activo)
                {
                    ViewBag.Error = "Usuario desactivado. Contacte al administrador";
                    _logger.LogWarning("Intento de login con usuario desactivado: {Usuario}", usuario);
                    return View();
                }

                // Guardar datos en sesión
                HttpContext.Session.SetString("Usuario", user.UsuarioLogin);
                HttpContext.Session.SetString("NombreCompleto", user.NombreCompleto);
                HttpContext.Session.SetString("Rol", user.Rol);
                HttpContext.Session.SetString("Email", user.Email);
                HttpContext.Session.SetInt32("IdUsuario", user.IdUsuario);

                _logger.LogInformation("Usuario {Usuario} ha iniciado sesión exitosamente", user.UsuarioLogin);

                // Redirigir según el rol
                return RedirectToAction("Index", "Registros");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar login");
                ViewBag.Error = "Error al iniciar sesión. Intente nuevamente";
                return View();
            }
        }

        // =============================================
        // GET: /Account/Logout
        // Cierra la sesión
        // =============================================
        public IActionResult Logout()
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");

                // Limpiar sesión
                HttpContext.Session.Clear();

                _logger.LogInformation("Usuario {Usuario} ha cerrado sesión", usuario);

                TempData["Success"] = "Sesión cerrada exitosamente";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cerrar sesión");
                return RedirectToAction("Login");
            }
        }

        // =============================================
        // GET: /Account/Register
        // Muestra el formulario de registro
        // =============================================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // =============================================
        // POST: /Account/Register
        // Procesa el registro de nuevo usuario
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Usuario model)
        {
            try
            {
                // Validar modelo
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                // Validar que las contraseñas coincidan
                if (model.Password != model.ConfirmarPassword)
                {
                    ModelState.AddModelError("ConfirmarPassword", "Las contraseñas no coinciden");
                    return View(model);
                }

                // Establecer rol por defecto
                model.Rol = "Usuario";
                model.Activo = true;

                // Registrar usuario
                string mensaje = _usuario.RegistrarUsuario(model);

                if (mensaje.Contains("✅"))
                {
                    TempData["Success"] = "Usuario registrado exitosamente. Ya puede iniciar sesión";
                    _logger.LogInformation("Nuevo usuario registrado: {Usuario}", model.UsuarioLogin);
                    return RedirectToAction("Login");
                }
                else
                {
                    ViewBag.Error = mensaje;
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar usuario");
                ViewBag.Error = "Error al registrar usuario";
                return View(model);
            }
        }

        // =============================================
        // GET: /Account/ChangePassword
        // Muestra formulario para cambiar contraseña
        // =============================================
        [HttpGet]
        public IActionResult ChangePassword()
        {
            // Verificar autenticación
            var usuario = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuario))
            {
                return RedirectToAction("Login");
            }

            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            var user = _usuario.Buscar(idUsuario ?? 0);

            if (user == null)
            {
                return RedirectToAction("Login");
            }

            return View(user);
        }

        // =============================================
        // POST: /Account/ChangePassword
        // Procesa el cambio de contraseña
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(Usuario model)
        {
            try
            {
                // Verificar autenticación
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login");
                }

                var idUsuario = HttpContext.Session.GetInt32("IdUsuario") ?? 0;

                // Validar que las contraseñas coincidan
                if (model.Password != model.ConfirmarPassword)
                {
                    ViewBag.Error = "Las contraseñas no coinciden";
                    return View(model);
                }

                // Cambiar contraseña
                string mensaje = _usuario.CambiarPassword(
                    idUsuario,
                    model.PasswordActual ?? "",
                    model.Password
                );

                if (mensaje.Contains("✅"))
                {
                    TempData["Success"] = mensaje;
                    _logger.LogInformation("Usuario {Usuario} cambió su contraseña", usuario);
                    return RedirectToAction("Index", "Registros");
                }
                else
                {
                    ViewBag.Error = mensaje;
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cambiar contraseña");
                ViewBag.Error = "Error al cambiar contraseña";
                return View(model);
            }
        }

        // =============================================
        // GET: /Account/Profile
        // Muestra el perfil del usuario
        // =============================================
        [HttpGet]
        public IActionResult Profile()
        {
            try
            {
                // Verificar autenticación
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login");
                }

                var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
                var user = _usuario.Buscar(idUsuario ?? 0);

                if (user == null)
                {
                    TempData["Error"] = "No se encontró el usuario";
                    return RedirectToAction("Login");
                }

                return View(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar perfil");
                return RedirectToAction("Index", "Registros");
            }
        }

        // =============================================
        // POST: /Account/UpdateProfile
        // Actualiza los datos del perfil
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProfile(Usuario model)
        {
            try
            {
                // Verificar autenticación
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login");
                }

                var idUsuario = HttpContext.Session.GetInt32("IdUsuario") ?? 0;
                model.IdUsuario = idUsuario;

                // Actualizar datos
                string mensaje = _usuario.Actualizar(model);

                if (mensaje.Contains("✅"))
                {
                    // Actualizar datos en sesión
                    HttpContext.Session.SetString("NombreCompleto", model.NombreCompleto);
                    HttpContext.Session.SetString("Email", model.Email);

                    TempData["Success"] = mensaje;
                    _logger.LogInformation("Usuario {Usuario} actualizó su perfil", usuario);
                }
                else
                {
                    TempData["Error"] = mensaje;
                }

                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar perfil");
                TempData["Error"] = "Error al actualizar perfil";
                return RedirectToAction("Profile");
            }
        }

        // =============================================
        // GET: /Account/AccessDenied
        // Página de acceso denegado
        // =============================================
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
