using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace ProySistemaVenta.Models
{
    [Table("TB_DETALLE_VENTA")]
    public class DetalleVenta
    {
        [Key]
        [Column("id_detalle")]
        public int IdDetalle { get; set; }

        [Required]
        [Column("cantidad")]
        public int Cantidad { get; set; }

        [Required]
        [Column("precio_unitario", TypeName = "decimal(10,2)")]
        public decimal PrecioUnitario { get; set; }

        [Required]
        [Column("subtotal", TypeName = "decimal(10,2)")]
        public decimal Subtotal { get; set; }

        [Column("garantia_extendida_meses")]
        public int GarantiaExtendidaMeses { get; set; }

        [Column("costo_garantia", TypeName = "decimal(10,2)")]
        public decimal CostoGarantia { get; set; }

        [Column("id_venta")]
        public int IdVenta { get; set; }

        [ForeignKey("IdVenta")]
        [JsonProperty("idVentaNavigation")]
        public virtual Venta Venta { get; set; } = null!;

        [Column("id_producto")]
        public int IdProducto { get; set; }

        [ForeignKey("IdProducto")]
        [JsonProperty("idProductoNavigation")]
        public virtual Producto Producto { get; set; } = null!;
    }
}