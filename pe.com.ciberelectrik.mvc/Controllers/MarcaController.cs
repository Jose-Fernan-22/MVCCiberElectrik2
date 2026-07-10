using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pe.com.ciberelectrik.mvc.Models;
using pe.com.ciberelectrik.mvc.Models.db;
using System.Diagnostics;

namespace pe.com.ciberelectrik.mvc.Controllers
{
    public class MarcaController : Controller
    {
        // Creamos un objeto del contexto
        private readonly ApplicationDbContext db;

        public MarcaController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: Marca
        // Listar todas las marcas
        public IActionResult Index()
        {
            return View(db.marca.ToList());
        }

        // GET: Marca/Create
        public IActionResult Create()
        {
            return View();
        }

        // GET: Marca/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var marca = db.marca.Find(id);
            if (marca == null)
            {
                return NotFound();
            }
            else
            {
                return View(marca);
            }
        }

        // GET: Marca/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var marca = db.marca.Find(id);
            if (marca == null)
            {
                return NotFound();
            }
            else
            {
                return View(marca);
            }
        }

        // GET: Marca/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var marca = db.marca.Find(id);
            if (marca == null)
            {
                return NotFound();
            }
            else
            {
                return View(marca);
            }
        }

        // GET: Marca/Enable/5
        public IActionResult Enable(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var marca = db.marca.Find(id);
            if (marca == null)
            {
                return NotFound();
            }
            else
            {
                return View(marca);
            }
        }

        // ACCIONES -> POST

        // POST: Marca/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("nombre, estado")] Marca obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.marca.Add(obj);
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

        // POST: Marca/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int? id, [Bind("codigo, nombre, estado")] Marca obj)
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

        // POST: Marca/Delete/5
        // Eliminación lógica (Deshabilitar)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int? id, [Bind("codigo, nombre, estado")] Marca obj)
        {
            try
            {
                var marca = db.marca.Find(id);
                if (marca != null)
                {
                    marca.estado = false;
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

        // POST: Marca/Enable/5
        // Habilitar marca
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enable(int? id, [Bind("codigo, nombre, estado")] Marca obj)
        {
            try
            {
                var marca = db.marca.Find(id);
                if (marca != null)
                {
                    marca.estado = true;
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