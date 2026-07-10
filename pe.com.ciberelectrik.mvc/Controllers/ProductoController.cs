using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using pe.com.ciberelectrik.mvc.Models;
using pe.com.ciberelectrik.mvc.Models.db;
using System.Diagnostics;
using System.Net;

namespace pe.com.ciberelectrik.mvc.Controllers
{
    public class ProductoController : Controller
    {
        private readonly ApplicationDbContext db;

        public ProductoController(ApplicationDbContext context)
        {
            db = context;
        }

        //Creamos un procedimiento para cargar los combos de categoria y marca
        private void CargarCombos(int? codcat=null, int? codmar=null)
        {
            ViewBag.codcat = new SelectList(db.categoria, "codigo", "nombre", codcat);
            ViewBag.codmar = new SelectList(db.marca, "codigo", "nombre", codmar);
        }

        //rutas
        public IActionResult Index()
        {
            var producto = db.producto
                .Include(p => p.marca)
                .Include(p => p.categoria).ToList();
            return View(producto);
        }

        public IActionResult Create()
        {
            CargarCombos();
            return View();
        }

        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var producto = db.producto.Find(id);
            if (producto == null)
            {
                return NotFound();
            }
            else
            {
                //valores del combo
                CargarCombos(producto.codcat, producto.codmar);
                return View(producto);
            }
        }

        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var producto = db.producto
                .Include(p=> p.marca)
                .Include(p=> p.categoria)
                .FirstOrDefault(p=> p.codigo == id);
            if (producto == null)
            {
                return NotFound();
            }
            else
            {
                return View(producto);
            }
        }

        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var producto = db.producto
                .Include(p => p.marca)
                .Include(p => p.categoria)
                .FirstOrDefault(p => p.codigo == id);
            if (producto == null)
            {
                return NotFound();
            }
            else
            {
                return View(producto);
            }
        }

        public IActionResult Enable(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var producto = db.producto
                .Include(p => p.marca)
                .Include(p => p.categoria)
                .FirstOrDefault(p => p.codigo == id);
            if (producto == null)
            {
                return NotFound();
            }
            else
            {
                return View(producto);
            }
        }

        //acciones -> Post
        [HttpPost]
        public IActionResult Create([Bind("nombre,descripcion,precio,cantidad," +
            "fechaingreso,estado,codmar,codcat")] Producto obj)
        {
            try
            {
                ModelState.Remove("marca");
                ModelState.Remove("categoria");

                if (ModelState.IsValid)
                {
                    db.producto.Add(obj);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                CargarCombos(obj.codcat, obj.codmar);
                return View(obj);
            }
            catch (Exception ex)
            {

                Debug.WriteLine(ex.Message);
                CargarCombos(obj.codcat, obj.codmar);
                return View(obj);
            }
        }

        [HttpPost]
        public IActionResult Edit(int? id, [Bind("codigo,nombre,descripcion,precio," +
            "cantidad,fechaingreso,estado,codmar,codcat")] Producto obj)
        {
            try
            {
                ModelState.Remove("marca");
                ModelState.Remove("categoria");
                if (ModelState.IsValid)
                {
                    db.Entry(obj).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                CargarCombos(obj.codcat, obj.codmar);
                return View(obj);
            }
            catch (Exception ex)
            {

                Debug.WriteLine(ex.Message);
                CargarCombos(obj.codcat, obj.codmar);
                return View(obj);
            }
        }

        [HttpPost]
        public IActionResult Delete(int? id, [Bind("codigo,nombre,estado")] Producto obj)
        {
            try
            {
                var producto = db.producto.Find(id);
                if (producto != null)
                {
                    producto.estado = false;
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
        public IActionResult Enable(int? id, [Bind("codigo,nombre,estado")] Producto obj)
        {
            try
            {
                var producto = db.producto.Find(id);
                if (producto != null)
                {
                    producto.estado = true;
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

        //limpiamos los objeto de memoria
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
