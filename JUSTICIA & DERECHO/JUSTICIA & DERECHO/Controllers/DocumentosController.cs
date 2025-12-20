using Microsoft.AspNetCore.Mvc;
using JUSTICIA___DERECHO.Models;
using JUSTICIA___DERECHO.Repositorio;

namespace JUSTICIA___DERECHO.Controllers
{
    public class DocumentosController : Controller
    {
        private readonly IDocumento _documento;
        private readonly ILogger<DocumentosController> _logger;

        public DocumentosController(
            IDocumento documento,
            ILogger<DocumentosController> logger)
        {
            _documento = documento;
            _logger = logger;
        }

        // =============================================
        // POST: /Documentos/Agregar
        // Agregar nuevo documento (AJAX)
        // =============================================
        [HttpPost]
        public IActionResult Agregar(
            int idRegistro,
            string nombreArchivo,
            string rutaArchivo,
            string tipoDocumento)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Usuario no autenticado"
                    });
                }

                // Validar datos
                if (string.IsNullOrEmpty(nombreArchivo) || string.IsNullOrEmpty(rutaArchivo))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Nombre y URL del documento son obligatorios"
                    });
                }

                // Validar que sea una URL válida
                if (!Uri.TryCreate(rutaArchivo, UriKind.Absolute, out _))
                {
                    return Json(new
                    {
                        success = false,
                        message = "La URL del documento no es válida"
                    });
                }

                // Agregar documento
                string mensaje = _documento.AgregarDocumento(
                    idRegistro,
                    nombreArchivo,
                    rutaArchivo,
                    tipoDocumento ?? "PDF",
                    usuario
                );

                bool exito = mensaje.Contains("✅");

                if (exito)
                {
                    // Obtener lista actualizada
                    var documentos = _documento.ListadoPorCaso(idRegistro);

                    return Json(new
                    {
                        success = true,
                        message = mensaje,
                        documentos = documentos.Select(d => new {
                            d.IdDocumento,
                            d.NombreArchivo,
                            d.RutaArchivo,
                            d.TipoDocumento,
                            FechaCarga = d.FechaCarga.ToString("dd/MM/yyyy HH:mm"),
                            d.UsuarioCarga
                        })
                    });
                }

                return Json(new { success = false, message = mensaje });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al agregar documento");
                return Json(new
                {
                    success = false,
                    message = "Error al agregar documento"
                });
            }
        }

        // =============================================
        // GET: /Documentos/Lista/5
        // Obtener documentos de un caso (AJAX)
        // =============================================
        [HttpGet]
        public IActionResult Lista(int id)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return Json(new
                    {
                        success = false,
                        message = "No autenticado"
                    });
                }

                var documentos = _documento.ListadoPorCaso(id);

                return Json(new
                {
                    success = true,
                    documentos = documentos.Select(d => new {
                        d.IdDocumento,
                        d.NombreArchivo,
                        d.RutaArchivo,
                        d.TipoDocumento,
                        FechaCarga = d.FechaCarga.ToString("dd/MM/yyyy HH:mm"),
                        d.UsuarioCarga
                    })
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos");
                return Json(new
                {
                    success = false,
                    message = "Error al cargar documentos"
                });
            }
        }

        // =============================================
        // POST: /Documentos/Eliminar/5
        // Eliminar documento (AJAX)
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
                    return Json(new
                    {
                        success = false,
                        message = "No autenticado"
                    });
                }

                // Solo Admin y Abogado pueden eliminar
                if (rol != "Admin" && rol != "Abogado")
                {
                    return Json(new
                    {
                        success = false,
                        message = "No tiene permiso para eliminar"
                    });
                }

                string mensaje = _documento.Eliminar(id);

                return Json(new
                {
                    success = mensaje.Contains("✅"),
                    message = mensaje
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar documento");
                return Json(new
                {
                    success = false,
                    message = "Error al eliminar"
                });
            }
        }

        // =============================================
        // GET: /Documentos/Abrir/5
        // Redirigir al enlace externo
        // =============================================
        [HttpGet]
        public IActionResult Abrir(int id)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }

                var documento = _documento.Buscar(id);

                if (documento == null)
                {
                    TempData["Error"] = "Documento no encontrado";
                    return RedirectToAction("Index", "Registros");
                }

                // Redirigir al enlace externo
                return Redirect(documento.RutaArchivo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al abrir documento");
                TempData["Error"] = "Error al abrir documento";
                return RedirectToAction("Index", "Registros");
            }
        }
    }
}
