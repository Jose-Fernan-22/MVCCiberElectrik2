using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pe.com.ciberelectrik.mvc.Models
{
    [Table("detalleticketpedido")]
    public class DetalleTicketPedido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Numero")]
        [Column("nrodet")]
        public int numerodetalle { get; set; }

        [Display(Name = "Cantidad")]
        [Required]
        [Column("canent")]
        public int cantidad { get; set; }

        [Display(Name = "Precio")]
        [Required]
        [Column("preent")]
        public decimal precio { get; set; }

        [Required]
        [Column("nroped")]
        public int nroped { get; set; }
        [ForeignKey("nroped")]
        [Display(Name = "Nro Pedido")]

        public virtual TicketPedido? ticketpedido { get; set; }

        [Required]
        [Column("codpro")]
        public int codpro { get; set; }
        [ForeignKey("codpro")]
        [Display(Name = "Producto")]

        public virtual Producto? producto { get; set; }
    }
}
