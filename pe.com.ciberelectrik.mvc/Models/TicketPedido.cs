using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ciberelectrik.mvc.Models
{
    [Table("ticketpedido")]
    public class TicketPedido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Numero")]
        [Column("nroped")]
        public int numeroticket { get; set; }

        [Display(Name = "Fec. Pedido")]
        [Required]
        [Column("fecped", TypeName = "date")]
        public DateTime fecha { get; set; }

        [Display(Name = "Estado")]
        [Required]
        [Column("estped")]
        public bool estado { get; set; }

        [Required]
        [Column("codemp")]
        public int codemp { get; set; }

        [ForeignKey("codemp")]
        [Display(Name = "Empleado")]
        public virtual Empleado? empleado { get; set; }

        [Required]
        [Column("codcli")]
        public int codcli { get; set; }
        [ForeignKey("codcli")]
        [Display(Name = "Cliente")]
        public virtual Cliente? cliente { get; set; }

        public virtual ICollection<DetalleTicketPedido> detalles { get; set; }

        public TicketPedido()
        {
            detalles = new HashSet<DetalleTicketPedido>();
        }

    }
}
