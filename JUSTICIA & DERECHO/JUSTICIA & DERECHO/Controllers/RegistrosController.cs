using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using JUSTICIA___DERECHO.Models;
using JUSTICIA___DERECHO.Repositorio;

namespace JUSTICIA___DERECHO.Controllers
{
    public class RegistrosController : Controller
    {
        private readonly IRegistro _registro;
        private readonly ISeguimiento _seguimiento;
        private readonly IDocumento _documento;
        private readonly ILogger<RegistrosController> _logger;
        private const int REGISTROS_POR_PAGINA = 7;

        public RegistrosController(
            IRegistro registro,
            ISeguimiento seguimiento,
            IDocumento documento,
            ILogger<RegistrosController> logger)
        {
            _registro = registro;
            _seguimiento = seguimiento;
            _documento = documento;
            _logger = logger;
        }

        // =============================================
        // GET: /Registros/Index
        // Lista todos los casos según el rol del usuario CON PAGINACIÓN
        // =============================================
        public IActionResult Index(int pagina = 1)
        {
            try
            {
                // Verificar si el usuario está logueado
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }

                // Obtener datos de la sesión para la lógica de visualización
                var rol = HttpContext.Session.GetString("Rol");
                var nombreCompleto = HttpContext.Session.GetString("NombreCompleto");

                IEnumerable<Registro> casos;

                // Lógica de permisos: Admin ve todo, Abogado solo lo suyo
                if (rol == "Admin")
                {
                    casos = _registro.Listado();
                    ViewBag.Titulo = "Todos los Casos";
                }
                else
                {
                    casos = _registro.BuscarPorAbogado(nombreCompleto ?? "");
                    ViewBag.Titulo = "Mis Casos";
                }

                // Aplicar paginación
                var totalRegistros = casos.Count();
                var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)REGISTROS_POR_PAGINA);

                // Validar página
                if (pagina < 1) pagina = 1;
                if (pagina > totalPaginas && totalPaginas > 0) pagina = totalPaginas;

                var casosPaginados = casos
                    .Skip((pagina - 1) * REGISTROS_POR_PAGINA)
                    .Take(REGISTROS_POR_PAGINA)
                    .ToList();

                // Datos de paginación
                ViewBag.PaginaActual = pagina;
                ViewBag.TotalPaginas = totalPaginas;
                ViewBag.TotalRegistros = totalRegistros;
                ViewBag.Usuario = nombreCompleto;
                ViewBag.Rol = rol;

                return View(casosPaginados);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar casos");
                TempData["Error"] = "Error al cargar los casos";
                return View(new List<Registro>());
            }
        }

        // =============================================
        // GET: /Registros/Create
        // =============================================
        public IActionResult Create()
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }
                CargarDatosSesion();
                var nombreCompleto = HttpContext.Session.GetString("NombreCompleto");

                var model = new Registro
                {
                    Abogado = nombreCompleto ?? "",
                    FechaIngreso = DateTime.Now,
                    UsuarioRegistro = usuario
                };

                PrepararDropdowns();
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar formulario de registro");
                return RedirectToAction("Index");
            }
        }

        // =============================================
        // POST: /Registros/Create
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Registro model)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }

                if (!ModelState.IsValid)
                {
                    PrepararDropdowns();
                    return View(model);
                }

                if (model.FechaVencimiento <= model.FechaIngreso)
                {
                    ModelState.AddModelError("FechaVencimiento", "La fecha de vencimiento debe ser posterior a la de ingreso");
                    PrepararDropdowns();
                    return View(model);
                }

                // Asignar metadatos del usuario logueado
                model.UsuarioRegistro = usuario;
                model.Abogado = HttpContext.Session.GetString("NombreCompleto") ?? model.Abogado;

                if (string.IsNullOrEmpty(model.NumeroCaso))
                {
                    model.NumeroCaso = GenerarNumeroCaso();
                }

                string mensaje = _registro.Agregar(model);

                if (mensaje.Contains("✅"))
                {
                    TempData["Success"] = mensaje;
                    return RedirectToAction("Index");
                }

                TempData["Error"] = mensaje;
                PrepararDropdowns();
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear caso");
                TempData["Error"] = "Error al registrar el caso";
                PrepararDropdowns();
                return View(model);
            }
        }

        // =============================================
        // GET: /Registros/Details/5
        // =============================================
        public IActionResult Details(int id)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }

                var caso = _registro.ObtenerConDetalles(id);
                if (caso == null)
                {
                    TempData["Error"] = "Caso no encontrado";
                    return RedirectToAction("Index");
                }

                var rol = HttpContext.Session.GetString("Rol");
                var nombreCompleto = HttpContext.Session.GetString("NombreCompleto");

                // Verificación de seguridad: Validar si puede ver el caso
                if (rol != "Admin" && caso.Abogado != nombreCompleto)
                {
                    TempData["Error"] = "No tiene permiso para ver este caso";
                    return RedirectToAction("Index");
                }

                ViewBag.Usuario = nombreCompleto;
                ViewBag.Rol = rol;
                return View(caso);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar detalle del caso {Id}", id);
                TempData["Error"] = "Error al cargar el caso";
                return RedirectToAction("Index");
            }
        }

        // =============================================
        // GET: /Registros/Edit/5
        // =============================================
        public IActionResult Edit(int id)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }

                var caso = _registro.Buscar(id);
                if (caso == null)
                {
                    TempData["Error"] = "Caso no encontrado";
                    return RedirectToAction("Index");
                }
                CargarDatosSesion();
                var rol = HttpContext.Session.GetString("Rol");
                var nombreCompleto = HttpContext.Session.GetString("NombreCompleto");

                if (rol != "Admin" && caso.Abogado != nombreCompleto)
                {
                    TempData["Error"] = "No tiene permiso para editar este caso";
                    return RedirectToAction("Index");
                }

                PrepararDropdowns(caso);
                return View(caso);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar formulario de edición");
                return RedirectToAction("Index");
            }
        }

        // =============================================
        // POST: /Registros/Edit/5
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Registro model)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }
                model.UsuarioRegistro = usuario;
                if (id != model.IdRegistro)
                {
                    TempData["Error"] = "ID no coincide";
                    return RedirectToAction("Index");
                }

                if (!ModelState.IsValid)
                {
                    PrepararDropdowns(model);
                    return View(model);
                }

                string mensaje = _registro.Actualizar(model);

                if (mensaje.Contains("✅"))
                {
                    TempData["Success"] = mensaje;
                    return RedirectToAction("Details", new { id = model.IdRegistro });
                }

                TempData["Error"] = mensaje;
                PrepararDropdowns(model);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar caso");
                TempData["Error"] = "Error al actualizar el caso";
                PrepararDropdowns(model);
                return View(model);
            }
        }

        // =============================================
        // POST: /Registros/Delete/5
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                var rol = HttpContext.Session.GetString("Rol");

                if (string.IsNullOrEmpty(usuario) || rol != "Admin")
                {
                    TempData["Error"] = "No tiene permiso para eliminar casos (Solo administradores)";
                    return RedirectToAction("Index");
                }

                string mensaje = _registro.Eliminar(id);
                TempData[mensaje.Contains("✅") ? "Success" : "Error"] = mensaje;

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar caso");
                TempData["Error"] = "Error al eliminar el caso";
                return RedirectToAction("Index");
            }
        }

        // =============================================
        // POST: /Registros/CambiarEstado (AJAX)
        // =============================================
        [HttpPost]
        public IActionResult CambiarEstado(int id, string nuevoEstado)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return Json(new { success = false, message = "No autenticado" });
                }

                string mensaje = _registro.CambiarEstado(id, nuevoEstado, usuario);

                return Json(new
                {
                    success = mensaje.Contains("✅"),
                    message = mensaje
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cambiar estado");
                return Json(new { success = false, message = "Error interno del servidor" });
            }
        }

        // =============================================
        // GET: /Registros/Buscar - CON PAGINACIÓN
        // =============================================
        public IActionResult Buscar(
            string? numeroCaso,
            string? estado,
            string? dependencia,
            DateTime? fechaDesde,
            DateTime? fechaHasta,
            int pagina = 1)
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }

                var rol = HttpContext.Session.GetString("Rol");
                var nombreCompleto = HttpContext.Session.GetString("NombreCompleto");

                // Filtro de seguridad: Solo Admin puede buscar en todos, otros buscan en sus propios casos
                string? abogado = (rol != "Admin") ? nombreCompleto : null;

                var casos = _registro.BuscarConFiltros(numeroCaso, abogado, estado, dependencia, fechaDesde, fechaHasta);

                // Aplicar paginación
                var totalRegistros = casos.Count();
                var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)REGISTROS_POR_PAGINA);

                if (pagina < 1) pagina = 1;
                if (pagina > totalPaginas && totalPaginas > 0) pagina = totalPaginas;

                var casosPaginados = casos
                    .Skip((pagina - 1) * REGISTROS_POR_PAGINA)
                    .Take(REGISTROS_POR_PAGINA)
                    .ToList();

                // Guardar filtros en ViewBag para mantenerlos en la paginación
                ViewBag.NumeroCaso = numeroCaso;
                ViewBag.Estado = estado;
                ViewBag.Dependencia = dependencia;
                ViewBag.FechaDesde = fechaDesde?.ToString("yyyy-MM-dd");
                ViewBag.FechaHasta = fechaHasta?.ToString("yyyy-MM-dd");

                ViewBag.PaginaActual = pagina;
                ViewBag.TotalPaginas = totalPaginas;
                ViewBag.TotalRegistros = totalRegistros;
                ViewBag.Titulo = "Resultados de Búsqueda";
                ViewBag.Usuario = nombreCompleto;
                ViewBag.Rol = rol;

                return View("Index", casosPaginados);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en búsqueda");
                return RedirectToAction("Index");
            }
        }

        // =============================================
        // GET: /Registros/ProximosVencimientos
        // =============================================
        public IActionResult ProximosVencimientos(int dias = 15 )
        {
            try
            {
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }
                CargarDatosSesion();
                var rol = HttpContext.Session.GetString("Rol");
                var nombreCompleto = HttpContext.Session.GetString("NombreCompleto");

                IEnumerable<Registro> casos;

                if (rol == "Admin")
                {
                    casos = _registro.CasosProximosVencer(dias);
                }
                else
                {
                    casos = _registro.CasosProximosVencer(dias)
                                     .Where(c => c.Abogado == nombreCompleto);
                }

                ViewBag.Titulo = $"Casos próximos a vencer (≤ {dias} días)";
                ViewBag.Dias = dias;

                return View(casos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar próximos vencimientos");
                TempData["Error"] = "Error al cargar los casos próximos a vencer";
                return RedirectToAction("Index");
            }
        }
        // =============================================
        // MÉTODOS AUXILIARES
        // =============================================

        private void PrepararDropdowns(Registro? model = null)
        {
            ViewBag.TiposCaso = new SelectList(new[] { "Violencia Familiar", "Pensión de Alimentos", "Lesiones Graves", "Divorcio", "Violación", "Robo", "Estafa", "Otro" }, model?.TipoCaso);
            ViewBag.Dependencias = new SelectList(new[] { "COMISARIA", "FISCALIA" }, model?.Dependencia);
            ViewBag.Estados = new SelectList(new[] { "Pendiente", "En Proceso", "Finalizado" }, model?.Estado);
        }

        private string GenerarNumeroCaso()
        {
            var año = DateTime.Now.Year;
            var cantidad = _registro.Listado().Count();
            return $"CASO-{año}-{(cantidad + 1):D4}";
        }
        protected void CargarDatosSesion()
        {
            ViewBag.Usuario = HttpContext.Session.GetString("NombreCompleto");
            ViewBag.Rol = HttpContext.Session.GetString("Rol");
        }
    }
}