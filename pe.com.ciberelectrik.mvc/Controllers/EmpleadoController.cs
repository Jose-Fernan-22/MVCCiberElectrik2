using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using pe.com.ciberelectrik.mvc.Models;
using pe.com.ciberelectrik.mvc.Models.db;
using System.Diagnostics;

namespace pe.com.ciberelectrik.mvc.Controllers
{
    public class EmpleadoController : Controller
    {
        private readonly ApplicationDbContext db;

        public EmpleadoController(ApplicationDbContext context)
        {
            db = context;
        }

        // Creamos un procedimiento para cargar los combos de distrito, rol, tipodocumento y sexo
        private void CargarCombos(int? coddis = null, int? codrol = null, int? codtipd = null, int? codsex = null)
        {
            ViewBag.coddis = new SelectList(db.distrito, "codigo", "nombre", coddis);
            ViewBag.codrol = new SelectList(db.rol, "codigo", "nombre", codrol);
            ViewBag.codtipd = new SelectList(db.tipodocumento, "codigo", "nombre", codtipd);
            ViewBag.codsex = new SelectList(db.sexo, "codigo", "nombre", codsex);
        }

        // GET: Empleado
        public IActionResult Index()
        {
            var empleado = db.empleado
                .Include(e => e.distrito)
                .Include(e => e.rol)
                .Include(e => e.tipodocumento)
                .Include(e => e.sexo)
                .ToList();
            return View(empleado);
        }

        // GET: Empleado/Create
        public IActionResult Create()
        {
            CargarCombos();
            return View();
        }

        // GET: Empleado/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var empleado = db.empleado.Find(id);
            if (empleado == null)
            {
                return NotFound();
            }
            else
            {
                // Valores de los combos
                CargarCombos(empleado.coddis, empleado.codrol, empleado.codtipd, empleado.codsex);
                return View(empleado);
            }
        }

        // GET: Empleado/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var empleado = db.empleado
                .Include(e => e.distrito)
                .Include(e => e.rol)
                .Include(e => e.tipodocumento)
                .Include(e => e.sexo)
                .FirstOrDefault(e => e.codigo == id);

            if (empleado == null)
            {
                return NotFound();
            }
            else
            {
                return View(empleado);
            }
        }

        // GET: Empleado/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var empleado = db.empleado
                .Include(e => e.distrito)
                .Include(e => e.rol)
                .Include(e => e.tipodocumento)
                .Include(e => e.sexo)
                .FirstOrDefault(e => e.codigo == id);

            if (empleado == null)
            {
                return NotFound();
            }
            else
            {
                return View(empleado);
            }
        }

        // GET: Empleado/Enable/5
        public IActionResult Enable(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var empleado = db.empleado
                .Include(e => e.distrito)
                .Include(e => e.rol)
                .Include(e => e.tipodocumento)
                .Include(e => e.sexo)
                .FirstOrDefault(e => e.codigo == id);

            if (empleado == null)
            {
                return NotFound();
            }
            else
            {
                return View(empleado);
            }
        }

        // ACCIONES -> POST

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("nombre,apellidopaterno,apellidomaterno,documento,direccion,telefono,celular,correo,usuario,clave,estado,coddis,codrol,codtipd,codsex")] Empleado obj)
        {
            try
            {
                // Ignoramos la validación de los objetos completos (virtuales)
                ModelState.Remove("distrito");
                ModelState.Remove("rol");
                ModelState.Remove("tipodocumento");
                ModelState.Remove("sexo");

                if (ModelState.IsValid)
                {
                    db.empleado.Add(obj);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                CargarCombos(obj.coddis, obj.codrol, obj.codtipd, obj.codsex);
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                CargarCombos(obj.coddis, obj.codrol, obj.codtipd, obj.codsex);
                return View(obj);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int? id, [Bind("codigo,nombre,apellidopaterno,apellidomaterno,documento,direccion,telefono,celular,correo,usuario,clave,estado,coddis,codrol,codtipd,codsex")] Empleado obj)
        {
            try
            {
                // Ignoramos la validación de los objetos completos (virtuales)
                ModelState.Remove("distrito");
                ModelState.Remove("rol");
                ModelState.Remove("tipodocumento");
                ModelState.Remove("sexo");

                if (ModelState.IsValid)
                {
                    db.Entry(obj).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                CargarCombos(obj.coddis, obj.codrol, obj.codtipd, obj.codsex);
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                CargarCombos(obj.coddis, obj.codrol, obj.codtipd, obj.codsex);
                return View(obj);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int? id, [Bind("codigo,nombre,estado")] Empleado obj)
        {
            try
            {
                var empleado = db.empleado.Find(id);
                if (empleado != null)
                {
                    empleado.estado = false;
                    db.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enable(int? id, [Bind("codigo,nombre,estado")] Empleado obj)
        {
            try
            {
                var empleado = db.empleado.Find(id);
                if (empleado != null)
                {
                    empleado.estado = true;
                    db.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return View();
            }
        }

        // Limpiamos los objetos de memoria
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
