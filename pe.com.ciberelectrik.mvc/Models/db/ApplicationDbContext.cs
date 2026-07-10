using Microsoft.EntityFrameworkCore;

namespace pe.com.ciberelectrik.mvc.Models.db
{
    public class ApplicationDbContext : DbContext
    {
        //llamamos a la cadena conexion
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options
            ): base(options) { }

        //por/ cada modelo generado debemos de realizar un DbSet
        public DbSet<Categoria> categoria { get; set; }
        public DbSet<Marca> marca { get; set; }
        public DbSet<Producto> producto { get; set; }

        // ---------- Nuevas tablas Simples ----------
        public DbSet<Distrito> distrito { get; set; }
        public DbSet<Rol> rol { get; set; }
        public DbSet<TipoDocumento> tipodocumento { get; set; }
        public DbSet<Sexo> sexo { get; set; }

        // ---------- Nuevas tablas Cruzadas ----------

        public DbSet<Empleado> empleado { get; set; }
        public DbSet<Cliente> cliente { get; set; }

        public DbSet<TicketPedido> ticketpedido { get; set; }
        public DbSet<DetalleTicketPedido> detalleticketpedido { get; set; }

    }
}
