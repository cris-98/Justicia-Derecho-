using Microsoft.AspNetCore.Mvc;
using JUSTICIA___DERECHO.Repositorio;

namespace JUSTICIA___DERECHO.Components
{
    public class ContadorVencimientosViewComponent : ViewComponent
    {
        private readonly IRegistro _registro;

        public ContadorVencimientosViewComponent(IRegistro registro)
        {
            _registro = registro;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var rol = HttpContext.Session.GetString("Rol");
            var nombreCompleto = HttpContext.Session.GetString("NombreCompleto");
            int dias = 15; // Mismo criterio que usas en tu controlador

            int total = 0;

            if (!string.IsNullOrEmpty(rol))
            {
                var casos = _registro.CasosProximosVencer(dias);

                if (rol == "Admin")
                {
                    total = casos.Count();
                }
                else
                {
                    total = casos.Count(c => c.Abogado == nombreCompleto);
                }
            }

            return View(total);
        }
    }
}
