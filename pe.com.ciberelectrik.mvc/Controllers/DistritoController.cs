using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pe.com.ciberelectrik.mvc.Models;
using pe.com.ciberelectrik.mvc.Models.db;
using System.Diagnostics;

namespace pe.com.ciberelectrik.mvc.Controllers
{
    public class DistritoController : Controller
    {
        // Creamos un objeto del contexto
        private readonly ApplicationDbContext db;

        public DistritoController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: Distrito
        // Listar todos los distritos
        public IActionResult Index()
        {
            return View(db.distrito.ToList());
        }

        // GET: Distrito/Create
        public IActionResult Create()
        {
            return View();
        }

        // GET: Distrito/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var distrito = db.distrito.Find(id);
            if (distrito == null)
            {
                return NotFound();
            }
            else
            {
                return View(distrito);
            }
        }

        // GET: Distrito/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var distrito = db.distrito.Find(id);
            if (distrito == null)
            {
                return NotFound();
            }
            else
            {
                return View(distrito);
            }
        }

        // GET: Distrito/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var distrito = db.distrito.Find(id);
            if (distrito == null)
            {
                return NotFound();
            }
            else
            {
                return View(distrito);
            }
        }

        // GET: Distrito/Enable/5
        public IActionResult Enable(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var distrito = db.distrito.Find(id);
            if (distrito == null)
            {
                return NotFound();
            }
            else
            {
                return View(distrito);
            }
        }

        // ACCIONES -> POST

        // POST: Distrito/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("nombre, estado")] Distrito obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.distrito.Add(obj);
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

        // POST: Distrito/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int? id, [Bind("codigo, nombre, estado")] Distrito obj)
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

        // POST: Distrito/Delete/5
        // Eliminación lógica (Deshabilitar)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int? id, [Bind("codigo, nombre, estado")] Distrito obj)
        {
            try
            {
                var distrito = db.distrito.Find(id);
                if (distrito != null)
                {
                    distrito.estado = false;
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

        // POST: Distrito/Enable/5
        // Habilitación lógica (Habilitar)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enable(int? id, [Bind("codigo, nombre, estado")] Distrito obj)
        {
            try
            {
                var distrito = db.distrito.Find(id);
                if (distrito != null)
                {
                    distrito.estado = true;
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