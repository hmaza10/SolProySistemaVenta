using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace ProySistemaVenta.Models
{
    [Table("TB_GARANTIA")]
    public class Garantia
    {
        [Key]
        [Column("id_garantia")]
        public int IdGarantia { get; set; }

        [Required]
        [StringLength(15)]
        [Column("codigo")]
        public string Codigo { get; set; } = null!;

        [Required]
        [Column("fecha_solicitud")]
        public DateTime FechaSolicitud { get; set; }

        [Required]
        [Column("fecha_vencimiento")]
        public DateTime FechaVencimiento { get; set; }

        [Required]
        [StringLength(250)]
        [Column("motivo")]
        public string Motivo { get; set; } = null!;

        [StringLength(300)]
        [Column("observaciones")]
        public string? Observaciones { get; set; }

        [Required]
        [StringLength(20)]
        [Column("estado")]
        public string Estado { get; set; } = null!;

        [Column("id_detalle")]
        public int IdDetalle { get; set; }

        [ForeignKey("IdDetalle")]
        [JsonProperty("idDetalleNavigation")]
        public virtual DetalleVenta DetalleVenta { get; set; } = null!;
    }
}