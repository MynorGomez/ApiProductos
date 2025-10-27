using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiProductos.Models
{
    [Table("productos")]
    public class Producto
    {
        [Key]
        public Int32 id_producto { get; set; }

        [Required]
        [StringLength(10)]
        public string codigo { get; set; }

        [Required]
        [StringLength(50)]
        public string producto { get; set; }

        [Required]
        [StringLength(300)]
        public string descripcion { get; set; }

        [StringLength(50)]
        public string? presentacion { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal? precio_costo { get; set; }

        public DateTime? fecha_vencimiento { get; set; }
    }
}
