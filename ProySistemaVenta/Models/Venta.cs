using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace ProySistemaVenta.Models
{
    [Table("TB_VENTA")]
    public class Venta
    {
        [Key]
        [Column("id_venta")]
        public int IdVenta { get; set; }

        [Required]
        [Column("fecha_venta")]
        public DateTime FechaVenta { get; set; }

        [Required]
        [Column("subtotal", TypeName = "decimal(10,2)")]
        public decimal Subtotal { get; set; }

        [Required]
        [Column("igv", TypeName = "decimal(10,2)")]
        public decimal Igv { get; set; }

        [Required]
        [Column("total", TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        [StringLength(20)]
        [Column("tipo_documento")]
        public string? TipoDocumento { get; set; }

        [StringLength(10)]
        [Column("serie")]
        public string? Serie { get; set; }

        [StringLength(20)]
        [Column("numero_documento")]
        public string? NumeroDocumento { get; set; }

        [Column("fecha_emision")]
        public DateTime? FechaEmision { get; set; }

        [Column("fecha_vencimiento")]
        public DateTime? FechaVencimiento { get; set; }

        [StringLength(30)]
        [Column("tipo_entrega")]
        public string? TipoEntrega { get; set; }

        [StringLength(200)]
        [Column("direccion_entrega")]
        public string? DireccionEntrega { get; set; }

        [StringLength(200)]
        [Column("referencia_entrega")]
        public string? ReferenciaEntrega { get; set; }

        [StringLength(50)]
        [Column("telefono_entrega")]
        public string? TelefonoEntrega { get; set; }

        [StringLength(300)]
        [Column("observaciones")]
        public string? Observaciones { get; set; }

        [Column("id_cliente")]
        public int IdCliente { get; set; }

        [ForeignKey("IdCliente")]
        [JsonProperty("idClienteNavigation")]
        public virtual Cliente Cliente { get; set; } = null!;

        [Column("id_asesor")]
        public int IdAsesor { get; set; }

        [ForeignKey("IdAsesor")]
        [JsonProperty("idAsesorNavigation")]
        public virtual AsesorVentas Asesor { get; set; } = null!;

        [JsonProperty("tbPago")]
        public virtual Pago? Pago { get; set; }

        [JsonProperty("tbDetalleVenta")]
        public virtual ICollection<DetalleVenta> Detalles { get; set; }
            = new List<DetalleVenta>();

        [Required]
        [StringLength(20)]
        [Column("estado")]
        public string Estado { get; set; } = null!;
    }
}