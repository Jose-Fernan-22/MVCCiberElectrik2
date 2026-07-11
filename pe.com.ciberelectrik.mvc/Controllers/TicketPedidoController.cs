using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pe.com.ciberelectrik.mvc.Models.db;

namespace pe.com.ciberelectrik.mvc.Controllers
{
    public class TicketPedidoController : Controller
    {
        private readonly ApplicationDbContext db;

        public TicketPedidoController(ApplicationDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            //consulta para mostrar todos los datos de los ticketsincluyendi 
            //empleado , cliente y detalles del ticket
            var ticket = db.ticketpedido
                .Include(t => t.empleado)
                .Include(t => t.cliente)
                .Include(t => t.detalles)
                .OrderBy(t => t.numeroticket).ToList();
            return View(ticket);
        } 

        public IActionResult Disable(int? id)
        {
            if(id == null)
            {
                return BadRequest();
            }
            var ticket = db.ticketpedido
                .Include(t => t.empleado)
                .Include(t => t.cliente)
                .Include(t => t.detalles)
                .FirstOrDefault(t => t.numeroticket== id);
            if (ticket == null)
            {
                return NotFound();
            }
            else
            {
                return View(ticket);
            }
        }
    }
}
