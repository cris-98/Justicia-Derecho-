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
        // Lista todos los casos
        // =============================================
        public IActionResult Index()
        {
            try
            {
                // ============================================
                // TODO: Descomentar cuando el módulo de Login esté listo
                // ============================================
                /*
                // Verificar si el usuario está logueado
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }

                // Obtener rol para decidir qué mostrar
                var rol = HttpContext.Session.GetString("Rol");
                var nombreCompleto = HttpContext.Session.GetString("NombreCompleto");
                */

                // ============================================
                // [SIMULACIÓN SIN LOGIN]: DATOS DE PRUEBA (eliminar cuando Login esté listo)
                // Usamos 'Admin' como rol de prueba, puedes cambiarlo a "Abogado" para probar la otra rama.
                // ============================================
                var usuario = "admin"; // [SIMULACIÓN SIN LOGIN]
                var rol = "Admin"; // [SIMULACIÓN SIN LOGIN]
                var nombreCompleto = "Administrador del Sistema"; // [SIMULACIÓN SIN LOGIN]

                IEnumerable<Registro> casos;

                // Si es Admin, muestra todos los casos
                // Si es Abogado, solo sus casos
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

                ViewBag.Usuario = nombreCompleto;
                ViewBag.Rol = rol;

                return View(casos);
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
        // Muestra formulario para nuevo caso
        // =============================================
        public IActionResult Create()
        {
            try
            {
                // ============================================
                // TODO: Descomentar cuando el módulo de Login esté listo
                // ============================================
                /*
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }
                var nombreCompleto = HttpContext.Session.GetString("NombreCompleto");
                */

                // ============================================
                // [SIMULACIÓN SIN LOGIN]: DATOS DE PRUEBA (eliminar cuando Login esté listo)
                // Se simulan los datos del usuario que registra el caso.
                // ============================================
                var usuario = "abogado_prueba"; // [SIMULACIÓN SIN LOGIN]
                var nombreCompleto = "Dr. Juan Pérez García"; // [SIMULACIÓN SIN LOGIN]

                var model = new Registro
                {
                    Abogado = nombreCompleto ?? "",
                    FechaIngreso = DateTime.Now,
                    UsuarioRegistro = usuario
                };

                // Preparar dropdowns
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
        // Procesa el formulario de nuevo caso
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Registro model)
        {
            try
            {
                // ============================================
                // TODO: Descomentar cuando el módulo de Login esté listo
                // ============================================
                /*
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }
                */

                // ============================================
                // [SIMULACIÓN SIN LOGIN]: DATOS DE PRUEBA (eliminar cuando Login esté listo)
                // Se simulan los datos del usuario que registra el caso.
                // ============================================
                var usuario = "abogado_prueba"; // [SIMULACIÓN SIN LOGIN]
                var nombreCompleto = "Dr. Juan Pérez García"; // [SIMULACIÓN SIN LOGIN]

                // Validar modelo
                if (!ModelState.IsValid)
                {
                    PrepararDropdowns();
                    return View(model);
                }

                // Validar fechas
                if (model.FechaVencimiento <= model.FechaIngreso)
                {
                    ModelState.AddModelError("FechaVencimiento",
                        "La fecha de vencimiento debe ser posterior a la fecha de ingreso");
                    PrepararDropdowns();
                    return View(model);
                }

                // Asegurar que los datos del usuario estén completos
                // NOTA: Se comenta la línea que usa Session y se usa la variable de prueba.
                // model.Abogado = HttpContext.Session.GetString("NombreCompleto") ?? model.Abogado;
                model.UsuarioRegistro = usuario;
                model.Abogado = nombreCompleto ?? model.Abogado; // [SIMULACIÓN SIN LOGIN] - Usar dato de prueba

                // Generar número de caso automático si no se proporcionó
                if (string.IsNullOrEmpty(model.NumeroCaso))
                {
                    model.NumeroCaso = GenerarNumeroCaso();
                }

                // Guardar en BD
                string mensaje = _registro.Agregar(model);

                if (mensaje.Contains("✅"))
                {
                    TempData["Success"] = mensaje;
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["Error"] = mensaje;
                    PrepararDropdowns();
                    return View(model);
                }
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
        // Ver detalle completo del caso
        // =============================================
        public IActionResult Details(int id)
        {
            try
            {
                // ============================================
                // TODO: Descomentar cuando el módulo de Login esté listo
                // ============================================
                /*
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }
                */

                // ============================================
                // [SIMULACIÓN SIN LOGIN]: DATOS DE PRUEBA (eliminar cuando Login esté listo)
                // Estos datos se usan para la verificación de permisos (Admin vs Abogado).
                // ============================================
                var usuario = "admin"; // [SIMULACIÓN SIN LOGIN]
                var rol = "Admin"; // [SIMULACIÓN SIN LOGIN]
                var nombreCompleto = "Administrador del Sistema"; // [SIMULACIÓN SIN LOGIN]


                // Obtener caso con todos sus detalles
                var caso = _registro.ObtenerConDetalles(id);

                if (caso == null)
                {
                    TempData["Error"] = "Caso no encontrado";
                    return RedirectToAction("Index");
                }

                // Verificar permiso (Admin ve todo, Abogado solo sus casos)
                // NOTA: Se comenta la línea que usa Session y se usa la variable de prueba.
                // var rol = HttpContext.Session.GetString("Rol");
                // var nombreCompleto = HttpContext.Session.GetString("NombreCompleto");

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
        // Muestra formulario para editar caso
        // =============================================
        public IActionResult Edit(int id)
        {
            try
            {
                // ============================================
                // TODO: Descomentar cuando el módulo de Login esté listo
                // ============================================
                /*
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }
                */

                // ============================================
                // [SIMULACIÓN SIN LOGIN]: DATOS DE PRUEBA (eliminar cuando Login esté listo)
                // Estos datos se usan para la verificación de permisos (Admin vs Abogado).
                // ============================================
                var usuario = "abogado_prueba"; // [SIMULACIÓN SIN LOGIN]
                var rol = "Abogado"; // [SIMULACIÓN SIN LOGIN]
                var nombreCompleto = "Dr. Juan Pérez García"; // [SIMULACIÓN SIN LOGIN]

                var caso = _registro.Buscar(id);

                if (caso == null)
                {
                    TempData["Error"] = "Caso no encontrado";
                    return RedirectToAction("Index");
                }

                // Verificar permiso
                // NOTA: Se comenta la línea que usa Session y se usa la variable de prueba.
                // var rol = HttpContext.Session.GetString("Rol");
                // var nombreCompleto = HttpContext.Session.GetString("NombreCompleto");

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
        // Procesa la edición del caso
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Registro model)
        {
            try
            {
                // ============================================
                // TODO: Descomentar cuando el módulo de Login esté listo
                // ============================================
                /*
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }
                */

                // [SIMULACIÓN SIN LOGIN]: DATOS DE PRUEBA para que la acción continúe sin sesión.
                // Puedes agregar aquí las variables si se necesitan para la lógica de actualización,
                // aunque para la lógica de `_registro.Actualizar(model)` no son estrictamente necesarias.
                var usuario = "abogado_prueba"; // [SIMULACIÓN SIN LOGIN]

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

                // Validar fechas
                if (model.FechaVencimiento <= model.FechaIngreso)
                {
                    ModelState.AddModelError("FechaVencimiento",
                        "La fecha de vencimiento debe ser posterior a la fecha de ingreso");
                    PrepararDropdowns(model);
                    return View(model);
                }

                // NOTA: No se usa HttpContext.Session para asegurar que el usuario
                // que está actualizando es el mismo que el abogado asociado al caso
                // en este punto, ya que la verificación de permisos se hizo en el GET/Edit.
                // Si esto es necesario, se deberían añadir variables de prueba para rol y nombre.

                string mensaje = _registro.Actualizar(model);

                if (mensaje.Contains("✅"))
                {
                    TempData["Success"] = mensaje;
                    return RedirectToAction("Details", new { id = model.IdRegistro });
                }
                else
                {
                    TempData["Error"] = mensaje;
                    PrepararDropdowns(model);
                    return View(model);
                }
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
        // Elimina un caso
        // =============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            try
            {
                // ============================================
                // TODO: Descomentar cuando el módulo de Login esté listo
                // ============================================
                /*
                var usuario = HttpContext.Session.GetString("Usuario");
                var rol = HttpContext.Session.GetString("Rol");

                if (string.IsNullOrEmpty(usuario) || rol != "Admin")
                {
                    TempData["Error"] = "No tiene permiso para eliminar casos";
                    return RedirectToAction("Index");
                }
                */

                // ============================================
                // [SIMULACIÓN SIN LOGIN]: DATOS DE PRUEBA (eliminar cuando Login esté listo)
                // Se simulan los permisos de un administrador para permitir la eliminación.
                // ============================================
                var usuario = "admin"; // [SIMULACIÓN SIN LOGIN]
                var rol = "Admin"; // [SIMULACIÓN SIN LOGIN]

                if (rol != "Admin") // [SIMULACIÓN SIN LOGIN] - Solo verificar rol de prueba
                {
                    TempData["Error"] = "No tiene permiso para eliminar casos";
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
        // POST: /Registros/CambiarEstado
        // Cambia el estado de un caso (AJAX)
        // =============================================
        [HttpPost]
        public IActionResult CambiarEstado(int id, string nuevoEstado)
        {
            try
            {
                // ============================================
                // TODO: Descomentar cuando el módulo de Login esté listo
                // ============================================
                /*
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return Json(new { success = false, message = "No autenticado" });
                }
                */

                // ============================================
                // [SIMULACIÓN SIN LOGIN]: DATOS DE PRUEBA (eliminar cuando Login esté listo)
                // Se simula el usuario que realiza el cambio de estado.
                // ============================================
                var usuario = "abogado_prueba"; // [SIMULACIÓN SIN LOGIN]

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
                return Json(new
                {
                    success = false,
                    message = "Error al cambiar estado"
                });
            }
        }

        // =============================================
        // GET: /Registros/Buscar
        // Búsqueda con filtros
        // =============================================
        public IActionResult Buscar(
            string? numeroCaso,
            string? estado,
            string? dependencia,
            DateTime? fechaDesde,
            DateTime? fechaHasta)
        {
            try
            {
                // ============================================
                // TODO: Descomentar cuando el módulo de Login esté listo
                // ============================================
                /*
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }

                var rol = HttpContext.Session.GetString("Rol");
                var nombreCompleto = HttpContext.Session.GetString("NombreCompleto");
                */

                // ============================================
                // [SIMULACIÓN SIN LOGIN]: DATOS DE PRUEBA (eliminar cuando Login esté listo)
                // Estos datos se usan para filtrar los casos por abogado si no es admin.
                // ============================================
                var usuario = "admin"; // [SIMULACIÓN SIN LOGIN]
                var rol = "Admin"; // [SIMULACIÓN SIN LOGIN]
                var nombreCompleto = "Administrador del Sistema"; // [SIMULACIÓN SIN LOGIN]

                // Si no es Admin, buscar solo en sus casos
                string? abogado = rol != "Admin" ? nombreCompleto : null;

                var casos = _registro.BuscarConFiltros(
                    numeroCaso,
                    abogado,
                    estado,
                    dependencia,
                    fechaDesde,
                    fechaHasta
                );

                ViewBag.Titulo = "Resultados de Búsqueda";
                ViewBag.Usuario = nombreCompleto;
                ViewBag.Rol = rol;

                // Mantener filtros en ViewBag para repoblar formulario
                ViewBag.NumeroCaso = numeroCaso;
                ViewBag.Estado = estado;
                ViewBag.Dependencia = dependencia;
                ViewBag.FechaDesde = fechaDesde;
                ViewBag.FechaHasta = fechaHasta;

                return View("Index", casos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en búsqueda");
                return RedirectToAction("Index");
            }
        }

        // =============================================
        // MÉTODOS AUXILIARES
        // =============================================

        /// <summary>
        /// Preparar dropdowns para los formularios
        /// </summary>
        private void PrepararDropdowns(Registro? model = null)
        {
            // Tipos de caso
            ViewBag.TiposCaso = new SelectList(new[]
            {
                "Violencia Familiar",
                "Pensión de Alimentos",
                "Lesiones Graves",
                "Divorcio",
                "Violación",
                "Robo",
                "Estafa",
                "Otro"
            }, model?.TipoCaso);

            // Dependencias
            ViewBag.Dependencias = new SelectList(new[]
            {
                "COMISARIA",
                "FISCALIA"
            }, model?.Dependencia);

            // Estados
            ViewBag.Estados = new SelectList(new[]
            {
                "Pendiente",
                "En Proceso",
                "Finalizado"
            }, model?.Estado);
        }

        /// <summary>
        /// Generar número de caso automático
        /// </summary>
        private string GenerarNumeroCaso()
        {
            var año = DateTime.Now.Year;
            var casos = _registro.Listado().Count();
            var numero = (casos + 1).ToString("D4"); // 0001, 0002, etc.
            return $"CASO-{año}-{numero}";
        }

    }
}

