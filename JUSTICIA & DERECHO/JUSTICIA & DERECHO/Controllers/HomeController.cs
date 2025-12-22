using Microsoft.AspNetCore.Mvc;
using JUSTICIA___DERECHO.Repositorio;

namespace JUSTICIA___DERECHO.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRegistro _registro;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            IRegistro registro,
            ILogger<HomeController> logger)
        {
            _registro = registro;
            _logger = logger;
        }

        // =============================================
        // GET: /Home/Index
        // Dashboard principal con estadísticas
        // =============================================
        public IActionResult Index()
        {
            try
            {
                // Verificar autenticación
                var usuario = HttpContext.Session.GetString("Usuario");
                if (string.IsNullOrEmpty(usuario))
                {
                    return RedirectToAction("Login", "Account");
                }

                var rol = HttpContext.Session.GetString("Rol");
                var nombreCompleto = HttpContext.Session.GetString("NombreCompleto");

                // Obtener casos según el rol
                IEnumerable<Models.Registro> casos;

                if (rol == "Admin")
                {
                    // Admin ve todos los casos
                    casos = _registro.Listado();
                    ViewBag.Titulo = "Dashboard Administrativo";
                }
                else
                {
                    // Abogado/Usuario solo ve sus casos
                    casos = _registro.BuscarPorAbogado(nombreCompleto ?? "");
                    ViewBag.Titulo = "Mi Dashboard";
                }

                // ==========================================
                // CALCULAR ESTADÍSTICAS
                // ==========================================
                ViewBag.TotalCasos = casos.Count();
                ViewBag.CasosPendientes = casos.Count(c => c.Estado == "Pendiente");
                ViewBag.CasosEnProceso = casos.Count(c => c.Estado == "En Proceso");
                ViewBag.CasosFinalizados = casos.Count(c => c.Estado == "Finalizado");

                // Casos próximos a vencer (7 días o menos)
                var casosUrgentes = _registro.CasosProximosVencer(15)
                    .Where(c => rol == "Admin" || c.Abogado == nombreCompleto)
                    .Take(5)
                    .ToList();

                ViewBag.CasosUrgentes = casosUrgentes;
                ViewBag.CasosVencidos = casosUrgentes.Count(c => c.DiasRestantes < 0);

                // ==========================================
                // ESTADÍSTICAS POR DEPENDENCIA
                // ==========================================
                var totalCasos = casos.Count();
                if (totalCasos > 0)
                {
                    var casosComisaria = casos.Count(c => c.Dependencia == "COMISARIA");
                    var casosFiscalia = casos.Count(c => c.Dependencia == "FISCALIA");

                    ViewBag.PorcentajeComisaria = (casosComisaria * 100) / totalCasos;
                    ViewBag.PorcentajeFiscalia = (casosFiscalia * 100) / totalCasos;
                }
                else
                {
                    ViewBag.PorcentajeComisaria = 0;
                    ViewBag.PorcentajeFiscalia = 0;
                }

                // ==========================================
                // ESTADÍSTICAS POR TIPO DE CASO (Solo Admin)
                // ==========================================
                if (rol == "Admin")
                {
                    var tiposCaso = casos
                        .GroupBy(c => c.TipoCaso)
                        .Select(g => new
                        {
                            Tipo = g.Key,
                            Cantidad = g.Count()
                        })
                        .OrderByDescending(x => x.Cantidad)
                        .Take(5)
                        .ToList();

                    ViewBag.TiposCaso = tiposCaso;
                }

                ViewBag.Usuario = nombreCompleto;
                ViewBag.Rol = rol;

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar dashboard");
                TempData["Error"] = "Error al cargar el dashboard";
                return RedirectToAction("Login", "Account");
            }
        }

        // =============================================
        // GET: /Home/Privacy
        // =============================================
        public IActionResult Privacy()
        {
            return View();
        }
    }
}


