using Microsoft.AspNetCore.Mvc;

namespace pe.com.ciberelectrik.mvc.Controllers
{
    public class MenuController : Controller
    {
        public IActionResult Index()
        {
            if(HttpContext.Session.GetString("usuemp") == null)
            {
                return RedirectToAction("Index", "Inicio");
            }
            return View();
        }
    }
}
