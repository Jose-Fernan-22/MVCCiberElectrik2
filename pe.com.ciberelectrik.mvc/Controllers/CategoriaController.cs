using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pe.com.ciberelectrik.mvc.Models;
using pe.com.ciberelectrik.mvc.Models.db;
using System.Diagnostics;
using System.Net;

namespace pe.com.ciberelectrik.mvc.Controllers
{
    public class CategoriaController : Controller
    {
        //creamos un objeto del contexto
        private readonly ApplicationDbContext db;

        public CategoriaController(ApplicationDbContext context) {
            db = context;
        }

        //primero manejamos las rutas 
        // GET: Categoria
        //[HttpGet] -> se entiende por defecto
        //listar

        public IActionResult Index()
        {
            return View(db.categoria.ToList());
        }

        //GET: Categoria/Create
        public IActionResult Create()
        {
            return View();
        }
        // GET: Categoria/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var categoria = db.categoria.Find(id);
            if (categoria == null)
            {
                return NotFound();
            }
            else
            {
                return View(categoria);
            }

        }
        // GET: Categoria/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var categoria = db.categoria.Find(id);
            if (categoria == null)
            {
                return NotFound();
            }
            else
            {
                return View(categoria);
            }

        }

        //GET: Categoria/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return BadRequest(); 
            }

            var categoria = db.categoria.Find(id);
            if (categoria == null)
            {
                return NotFound();
            }
            else
            {
                return View(categoria);
            }

        }
        //GET: Categoria/Enable/5

        public IActionResult Enable(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var categoria = db.categoria.Find(id);
            if (categoria == null)
            {
                return NotFound();
            }
            else
            {
                return View(categoria);
            }

        }

        //acciones -> Post
        //POST: Categoria/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("nombre, estado")] Categoria obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.categoria.Add(obj);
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

        //POST: Categoria/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int? id, [Bind("codigo, nombre, estado")] Categoria obj)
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

        //POST: Categoria/Delete/5
        //Eliminacion fisica
        //[HttpPost]
        //public IActionResult Delete(int? id, [Bind(Include = "codigo, nombre, estado")] Categoria obj)
        //{
        //    try
        //    {


        //        db.categoria.Remove(obj);
        //        db.SaveChanges();
        //        return RedirectToAction("Index");

        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine(ex.Message);
        //        return View();
        //    }
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int? id, [Bind("codigo, nombre, estado")] Categoria obj)
        {
            try
            {
                var categoria = db.categoria.Find(id);
                if (categoria != null)
                {
                    categoria.estado = false;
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

        //POST: Categiria/Enable/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enable(int? id, [Bind("codigo, nombre, estado")] Categoria obj)
        {
            try
            {
                var categoria = db.categoria.Find(id);
                if (categoria != null)
                {
                    categoria.estado = true;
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

        //limpiamos los obj de memoria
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
