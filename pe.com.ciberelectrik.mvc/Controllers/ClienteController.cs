using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using pe.com.ciberelectrik.mvc.Models;
using pe.com.ciberelectrik.mvc.Models.db;
using System.Diagnostics;

namespace pe.com.ciberelectrik.mvc.Controllers
{
    public class ClienteController : Controller
    {
        private readonly ApplicationDbContext db;

        public ClienteController(ApplicationDbContext context)
        {
            db = context;
        }

        // Procedimiento para cargar los combos de distrito, tipodocumento y sexo
        private void CargarCombos(int? coddis = null, int? codtipd = null, int? codsex = null)
        {
            ViewBag.coddis = new SelectList(db.distrito, "codigo", "nombre", coddis);
            ViewBag.codtipd = new SelectList(db.tipodocumento, "codigo", "nombre", codtipd);
            ViewBag.codsex = new SelectList(db.sexo, "codigo", "nombre", codsex);
        }

        // GET: Cliente
        public IActionResult Index()
        {
            var cliente = db.cliente
                .Include(c => c.distrito)
                .Include(c => c.tipodocumento)
                .Include(c => c.sexo)
                .ToList();
            return View(cliente);
        }

        // GET: Cliente/Create
        public IActionResult Create()
        {
            CargarCombos();
            return View();
        }

        // GET: Cliente/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var cliente = db.cliente.Find(id);
            if (cliente == null)
            {
                return NotFound();
            }
            else
            {
                // Valores de los combos
                CargarCombos(cliente.coddis, cliente.codtipd, cliente.codsex);
                return View(cliente);
            }
        }

        // GET: Cliente/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var cliente = db.cliente
                .Include(c => c.distrito)
                .Include(c => c.tipodocumento)
                .Include(c => c.sexo)
                .FirstOrDefault(c => c.codigo == id);

            if (cliente == null)
            {
                return NotFound();
            }
            else
            {
                return View(cliente);
            }
        }

        // GET: Cliente/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var cliente = db.cliente
                .Include(c => c.distrito)
                .Include(c => c.tipodocumento)
                .Include(c => c.sexo)
                .FirstOrDefault(c => c.codigo == id);

            if (cliente == null)
            {
                return NotFound();
            }
            else
            {
                return View(cliente);
            }
        }

        // GET: Cliente/Enable/5
        public IActionResult Enable(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            var cliente = db.cliente
                .Include(c => c.distrito)
                .Include(c => c.tipodocumento)
                .Include(c => c.sexo)
                .FirstOrDefault(c => c.codigo == id);

            if (cliente == null)
            {
                return NotFound();
            }
            else
            {
                return View(cliente);
            }
        }

        // ACCIONES -> POST

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("nombre,apellidopaterno,apellidomaterno,documento,direccion,telefono,celular,correo,estado,coddis,codtipd,codsex")] Cliente obj)
        {
            try
            {
                // 1. Ignorar objetos virtuales
                ModelState.Remove("distrito");
                ModelState.Remove("tipodocumento");
                ModelState.Remove("sexo");

                if (ModelState.IsValid)
                {
                    db.cliente.Add(obj);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                CargarCombos(obj.coddis, obj.codtipd, obj.codsex);
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                CargarCombos(obj.coddis, obj.codtipd, obj.codsex);
                return View(obj);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int? id, [Bind("codigo,nombre,apellidopaterno,apellidomaterno,documento,direccion,telefono,celular,correo,estado,coddis,codtipd,codsex")] Cliente obj)
        {
            try
            {
                // 1. Ignorar objetos virtuales
                ModelState.Remove("distrito");
                ModelState.Remove("tipodocumento");
                ModelState.Remove("sexo");

                if (ModelState.IsValid)
                {
                    db.Entry(obj).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                CargarCombos(obj.coddis, obj.codtipd, obj.codsex);
                return View(obj);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                CargarCombos(obj.coddis, obj.codtipd, obj.codsex);
                return View(obj);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int? id, [Bind("codigo,nombre,estado")] Cliente obj)
        {
            try
            {
                var cliente = db.cliente.Find(id);
                if (cliente != null)
                {
                    cliente.estado = false;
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
        public IActionResult Enable(int? id, [Bind("codigo,nombre,estado")] Cliente obj)
        {
            try
            {
                var cliente = db.cliente.Find(id);
                if (cliente != null)
                {
                    cliente.estado = true;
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
