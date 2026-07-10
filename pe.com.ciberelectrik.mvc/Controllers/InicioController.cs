using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pe.com.ciberelectrik.mvc.Models;
using pe.com.ciberelectrik.mvc.Models.db;
using System.Diagnostics;
using static System.Collections.Specialized.BitVector32;

namespace pe.com.ciberelectrik.mvc.Controllers
{
    public class InicioController : Controller
    {
        private readonly ApplicationDbContext db;

        public InicioController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: Inicio
        public IActionResult Index()
        {
            return View();
        }


        //POST : Inicio
        [HttpPost]
        public IActionResult Index(string txtUsu, string txtCla)
        {
            try
            {
                Empleado? empleado = db.empleado
                    .Include(e => e.rol)
                    .FirstOrDefault(e => e.usuario == txtUsu && e.clave == txtCla 
                    && e.estado == true
                );

                if (empleado != null)
                {
                    //Session["codemp"] = empleado.codigo;
                    //Session["usuemp"] = empleado.usuario;
                    //Session["empleado"] = empleado.nombre + " " + empleado.apellidopaterno + " " + empleado.apellidomaterno;
                    //Session["rol"] = empleado.rol.nombre;

                    HttpContext.Session.SetInt32("codemp", empleado.codigo);
                    HttpContext.Session.SetString("usuemp", empleado.usuario);
                    HttpContext.Session.SetString("empleado", empleado.nombre 
                        + " " 
                        + empleado.apellidopaterno 
                        + " " + empleado.apellidomaterno);
                    HttpContext.Session.SetString("rol", empleado.rol.nombre);

                    return RedirectToAction("Index", "Menu");
                }
                ViewBag.mensaje = "Usuario o Clave incorrecta ";
                return View();
            }
            catch (Exception ex)
            {

                Debug.WriteLine(ex.ToString());
                return View();
            }
        }
        //Get : CerrarSesion
        public IActionResult CerrarSesion()
        {
            //Session.Clear();
            //Session.Abandon();
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Inicio");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);

        }
    }
}
