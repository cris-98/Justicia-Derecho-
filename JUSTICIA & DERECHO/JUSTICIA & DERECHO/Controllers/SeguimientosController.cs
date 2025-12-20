using Microsoft.AspNetCore.Mvc;
using JUSTICIA___DERECHO.Models;
using JUSTICIA___DERECHO.Repositorio;

namespace JUSTICIA___DERECHO.Controllers
{
    public class SeguimientosController : Controller
    {
        private readonly ISeguimiento _seguimiento;
        private readonly ILogger<SeguimientosController> _logger;

        public SeguimientosController(
            ISeguimiento seguimiento,
            ILogger<SeguimientosController> logger)
        {
            _seguimiento = seguimiento;
            _logger = logger;
        }

        // =============================================
        // POST: /Seguimientos/Agregar
        // Agregar nuevo seguimiento (AJAX)
        // =============================================
        [HttpPost]
        public IActionResult Agregar(int idRegistro, string tipoMovimiento, string descripcion)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return Json(new { 
                        success = false, 
                        message = "Usuario no autenticado" 
                    });
                }

                // Validar datos
                if (string.IsNullOrEmpty(tipoMovimiento))
                {
                    return Json(new { 
                        success = false, 
                        message = "El tipo de movimiento es obligatorio" 
                    });
                }

                // Agregar seguimiento
                string mensaje = _seguimiento.AgregarSeguimiento(
                    idRegistro, 
                    tipoMovimiento, 
                    descripcion ?? "", 
                    usuario
                );

                bool exito = mensaje.Contains("✅");

                if (exito)
                {
                    // Obtener la lista actualizada
                    var seguimientos = _seguimiento.ListadoPorCaso(idRegistro);
                    
                    return Json(new { 
                        success = true, 
                        message = mensaje,
                        seguimientos = seguimientos.Select(s => new {
                            s.IdSeguimiento,
                            s.NumeroSeguimiento,
                            FechaSeguimiento = s.FechaSeguimiento.ToString("dd/MM/yyyy HH:mm"),
                            s.TipoMovimiento,
                            s.Descripcion,
                            s.UsuarioRegistro
                        })
                    });
                }

                return Json(new { success = false, message = mensaje });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al agregar seguimiento");
                return Json(new { 
                    success = false, 
                    message = "Error al agregar seguimiento" 
                });
            }
        }

        // =============================================
        // GET: /Seguimientos/Lista/5
        // Obtener seguimientos de un caso (AJAX)
        // =============================================
        [HttpGet]
        public IActionResult Lista(int id)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return Json(new { 
                        success = false, 
                        message = "No autenticado" 
                    });
                }

                var seguimientos = _seguimiento.ListadoPorCaso(id);

                return Json(new { 
                    success = true,
                    seguimientos = seguimientos.Select(s => new {
                        s.IdSeguimiento,
                        s.NumeroSeguimiento,
                        FechaSeguimiento = s.FechaSeguimiento.ToString("dd/MM/yyyy HH:mm"),
                        s.TipoMovimiento,
                        s.Descripcion,
                        s.UsuarioRegistro
                    })
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener seguimientos");
                return Json(new { 
                    success = false, 
                    message = "Error al cargar seguimientos" 
                });
            }
        }

        // =============================================
        // POST: /Seguimientos/Eliminar/5
        // Eliminar seguimiento (AJAX)
        // =============================================
        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                var rol = HttpContext.Session.GetString("Rol");

                if (string.IsNullOrEmpty(usuario))
                {
                    return Json(new { 
                        success = false, 
                        message = "No autenticado" 
                    });
                }

                // Solo Admin puede eliminar
                if (rol != "Admin")
                {
                    return Json(new { 
                        success = false, 
                        message = "No tiene permiso para eliminar" 
                    });
                }

                string mensaje = _seguimiento.Eliminar(id);

                return Json(new { 
                    success = mensaje.Contains("✅"), 
                    message = mensaje 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar seguimiento");
                return Json(new { 
                    success = false, 
                    message = "Error al eliminar" 
                });
            }
        }
    }
}
