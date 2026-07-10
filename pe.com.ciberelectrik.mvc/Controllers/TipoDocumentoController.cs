using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pe.com.ciberelectrik.mvc.Models;
using pe.com.ciberelectrik.mvc.Models.db;
using System.Diagnostics;

namespace pe.com.ciberelectrik.mvc.Controllers
{
    public class TipoDocumentoController : Controller
    {
        // Creamos un objeto del contexto
        private readonly ApplicationDbContext db;

        public TipoDocumentoController(ApplicationDbContext context)
        {
            db = context;
        }

        // GET: TipoDocumento
        // Listar todos los tipos de documento
        public IActionResult Index()
        {
            return View(db.tipodocumento.ToList());
        }

        // GET: TipoDocumento/Create
        public IActionResult Create()
        {
            return View();
        }

        // GET: TipoDocumento/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var tipoDocumento = db.tipodocumento.Find(id);
            if (tipoDocumento == null)
            {
                return NotFound();
            }
            else
            {
                return View(tipoDocumento);
            }
        }

        // GET: TipoDocumento/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var tipoDocumento = db.tipodocumento.Find(id);
            if (tipoDocumento == null)
            {
                return NotFound();
            }
            else
            {
                return View(tipoDocumento);
            }
        }

        // GET: TipoDocumento/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var tipoDocumento = db.tipodocumento.Find(id);
            if (tipoDocumento == null)
            {
                return NotFound();
            }
            else
            {
                return View(tipoDocumento);
            }
        }

        // GET: TipoDocumento/Enable/5
        public IActionResult Enable(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var tipoDocumento = db.tipodocumento.Find(id);
            if (tipoDocumento == null)
            {
                return NotFound();
            }
            else
            {
                return View(tipoDocumento);
            }
        }

        // ACCIONES -> POST

        // POST: TipoDocumento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("nombre, estado")] TipoDocumento obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    db.tipodocumento.Add(obj);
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

        // POST: TipoDocumento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int? id, [Bind("codigo, nombre, estado")] TipoDocumento obj)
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

        // POST: TipoDocumento/Delete/5
        // Eliminación lógica (Deshabilitar)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int? id, [Bind("codigo, nombre, estado")] TipoDocumento obj)
        {
            try
            {
                var tipoDocumento = db.tipodocumento.Find(id);
                if (tipoDocumento != null)
                {
                    tipoDocumento.estado = false;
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

        // POST: TipoDocumento/Enable/5
        // Habilitación lógica (Habilitar)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enable(int? id, [Bind("codigo, nombre, estado")] TipoDocumento obj)
        {
            try
            {
                var tipoDocumento = db.tipodocumento.Find(id);
                if (tipoDocumento != null)
                {
                    tipoDocumento.estado = true;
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