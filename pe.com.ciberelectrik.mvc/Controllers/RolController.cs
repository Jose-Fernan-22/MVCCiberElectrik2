using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pe.com.ciberelectrik.mvc.Models;
using pe.com.ciberelectrik.mvc.Models.db;
using System.Diagnostics;

namespace pe.com.ciberelectrik.mvc.Controllers
{
    public class RolController : Controller
    {
        // Creamos un objeto del contexto
        private readonly ApplicationDbContext db;

        public RolController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: Rol
        // Listar todos los roles
        public IActionResult Index()
        {
            return View(db.rol.ToList());
        }

        // GET: Rol/Create
        public IActionResult Create()
        {
            return View();
        }

        // GET: Rol/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var rol = db.rol.Find(id);
            if (rol == null)
            {
                return NotFound();
            }
            else
            {
                return View(rol);
            }
        }

        // GET: Rol/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var rol = db.rol.Find(id);
            if (rol == null)
            {
                return NotFound();
            }
            else
            {
                return View(rol);
            }
        }

        // GET: Rol/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var rol = db.rol.Find(id);
            if (rol == null)
            {
                return NotFound();
            }
            else
            {
                return View(rol);
            }
        }

        // GET: Rol/Enable/5
        public IActionResult Enable(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var rol = db.rol.Find(id);
            if (rol == null)
            {
                return NotFound();
            }
            else
            {
                return View(rol);
            }
        }

        // ACCIONES -> POST

        // POST: Rol/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("nombre, estado")] Rol obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.rol.Add(obj);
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

        // POST: Rol/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int? id, [Bind("codigo, nombre, estado")] Rol obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.Entry(obj).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return View();
            }
        }

        // POST: Rol/Delete/5
        // Eliminación lógica (Deshabilitar)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int? id, [Bind("codigo, nombre, estado")] Rol obj)
        {
            try
            {
                var rol = db.rol.Find(id);
                if (rol != null)
                {
                    rol.estado = false;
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

        // POST: Rol/Enable/5
        // Habilitación lógica (Habilitar)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enable(int? id, [Bind("codigo, nombre, estado")] Rol obj)
        {
            try
            {
                var rol = db.rol.Find(id);
                if (rol != null)
                {
                    rol.estado = true;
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
