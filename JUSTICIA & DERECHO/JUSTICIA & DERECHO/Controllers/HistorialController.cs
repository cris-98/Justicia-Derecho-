using Microsoft.AspNetCore.Mvc;
using JUSTICIA___DERECHO.Models;
using JUSTICIA___DERECHO.Repositorio;

namespace JUSTICIA___DERECHO.Controllers
{
    public class HistorialController : Controller
    {
        private readonly IHistorialCambio _historial;
        private readonly ILogger<HistorialController> _logger;

        public HistorialController(
            IHistorialCambio historial,
            ILogger<HistorialController> logger)
        {
            _historial = historial;
            _logger = logger;
        }

        // =============================================
        // GET: /Historial/Index
        // Lista todo el historial (Solo Admin)
        // =============================================
        public IActionResult Index()
        {
            try
            {
                // Verificar sesión
                var usuario = HttpContext.Session.GetString("Usuario");
                var rol = HttpContext.Session.GetString("Rol");

                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }

                // Solo Admin puede ver el historial
                if (rol != "Admin")
                {
                    TempData["Error"] = "No tiene permiso para ver el historial";
                    return RedirectToAction("Index", "Registros");
                }

                var historial = _historial.Listado();

                ViewBag.Usuario = HttpContext.Session.GetString("NombreCompleto");
                ViewBag.Rol = rol;

                return View(historial);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar historial");
                TempData["Error"] = "Error al cargar el historial";
                return View(new List<HistorialCambio>());
            }
        }

        // =============================================
        // GET: /Historial/PorCaso/5
        // Ver historial de un caso específico
        // =============================================
        public IActionResult PorCaso(int id)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }

                var historial = _historial.ListadoPorCaso(id);

                ViewBag.Usuario = HttpContext.Session.GetString("NombreCompleto");
                ViewBag.Rol = HttpContext.Session.GetString("Rol");
                ViewBag.IdRegistro = id;

                return View("Index", historial);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar historial del caso {Id}", id);
                TempData["Error"] = "Error al cargar el historial del caso";
                return RedirectToAction("Index", "Registros");
            }
        }

        // =============================================
        // GET: /Historial/Buscar
        // Buscar historial con filtros
        // =============================================
        public IActionResult Buscar(
            int? idRegistro,
            string? usuario,
            string? campoModificado,
            DateTime? fechaDesde,
            DateTime? fechaHasta)
        {
            try
            {
                var usuarioSesion = HttpContext.Session.GetString("Usuario");
                var rol = HttpContext.Session.GetString("Rol");

                if (string.IsNullOrEmpty(usuarioSesion))
                {
                    return RedirectToAction("Login", "Account");
                }

                // Solo Admin puede buscar
                if (rol != "Admin")
                {
                    TempData["Error"] = "No tiene permiso para buscar en el historial";
                    return RedirectToAction("Index", "Registros");
                }

                var historial = _historial.BuscarConFiltros(
                    idRegistro,
                    usuario,
                    campoModificado,
                    fechaDesde,
                    fechaHasta
                );

                ViewBag.Usuario = HttpContext.Session.GetString("NombreCompleto");
                ViewBag.Rol = rol;
                ViewBag.Titulo = "Resultados de Búsqueda";

                // Mantener filtros en ViewBag
                ViewBag.IdRegistro = idRegistro;
                ViewBag.UsuarioFiltro = usuario;
                ViewBag.CampoModificado = campoModificado;
                ViewBag.FechaDesde = fechaDesde?.ToString("yyyy-MM-dd");
                ViewBag.FechaHasta = fechaHasta?.ToString("yyyy-MM-dd");

                return View("Index", historial);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en búsqueda de historial");
                return RedirectToAction("Index");
            }
        }

        // =============================================
        // POST: /Historial/Eliminar/5
        // Eliminar registro de historial (Solo Admin)
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                var rol = HttpContext.Session.GetString("Rol");

                if (string.IsNullOrEmpty(usuario) || rol != "Admin")
                {
                    TempData["Error"] = "No tiene permiso para eliminar registros";
                    return RedirectToAction("Index");
                }

                string mensaje = _historial.Eliminar(id);
                TempData[mensaje.Contains("✅") ? "Success" : "Error"] = mensaje;

                _logger.LogInformation("Usuario {Usuario} eliminó registro de historial {Id}", usuario, id);

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar registro de historial");
                TempData["Error"] = "Error al eliminar el registro";
                return RedirectToAction("Index");
            }
        }
    }
}
