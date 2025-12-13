using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using JUSTICIA___DERECHO.Models;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc;

namespace JUSTICIA___DERECHO.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {/*
            if (Session["AUNTENTICADO"] == null || !(bool)Session["AUNTENTICADO"])
            {
                return RedirectToAction("Login", "Account");
            }
            ViewBag.Usuario = Session["USUARIO"];
*/
            return View();
        }
        public ActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View("~/Views/Account/Login.cshtml");
        }
    }
}
       

