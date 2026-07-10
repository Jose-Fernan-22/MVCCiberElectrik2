using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pe.com.ciberelectrik.mvc.Models;
using pe.com.ciberelectrik.mvc.Models.db;
using System.Diagnostics;

namespace pe.com.ciberelectrik.mvc.Controllers
{ 
    public class SexoController : Controller
    {
        // Creamos un objeto del contexto
        private readonly ApplicationDbContext db;

        public SexoController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: Sexo
        // Listar todos los registros de sexo
        public IActionResult Index()
        {
            return View(db.sexo.ToList());
        }

        // GET: Sexo/Create
        public IActionResult Create()
        {
            return View();
        }

        // GET: Sexo/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var sexo = db.sexo.Find(id);
            if (sexo == null)
            {
                return NotFound();
            }
            else
            {
                return View(sexo);
            }
        }

        // GET: Sexo/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var sexo = db.sexo.Find(id);
            if (sexo == null)
            {
                return NotFound();
            }
            else
            {
                return View(sexo);
            }
        }

        // GET: Sexo/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var sexo = db.sexo.Find(id);
            if (sexo == null)
            {
                return NotFound();
            }
            else
            {
                return View(sexo);
            }
        }

        // GET: Sexo/Enable/5
        public IActionResult Enable(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var sexo = db.sexo.Find(id);
            if (sexo == null)
            {
                return NotFound();
            }
            else
            {
                return View(sexo);
            }
        }

        // ACCIONES -> POST

        // POST: Sexo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("nombre, estado")] Sexo obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.sexo.Add(obj);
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

        // POST: Sexo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int? id, [Bind("codigo, nombre, estado")] Sexo obj)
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

        // POST: Sexo/Delete/5
        // Eliminación lógica (Deshabilitar)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int? id, [Bind("codigo, nombre, estado")] Sexo obj)
        {
            try
            {
                var sexo = db.sexo.Find(id);
                if (sexo != null)
                {
                    sexo.estado = false;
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

        // POST: Sexo/Enable/5
        // Habilitación lógica (Habilitar)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enable(int? id, [Bind("codigo, nombre, estado")] Sexo obj)
        {
            try
            {
                var sexo = db.sexo.Find(id);
                if (sexo != null)
                {
                    sexo.estado = true;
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