using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProySistemaVenta.Models
{
    [Table("TB_ASESOR_VENTAS")]
    public class AsesorVentas
    {
        [Key]
        [Column("id_asesor")]
        public int IdAsesor { get; set; }

        [Required]
        [StringLength(100)]
        [Column("nombres")]
        public string Nombres { get; set; } = null!;

        [Required]
        [StringLength(100)]
        [Column("apellidos")]
        public string Apellidos { get; set; } = null!;

        [Required]
        [StringLength(8)]
        [Column("dni")]
        public string Dni { get; set; } = null!;

        [StringLength(20)]
        [Column("telefono")]
        public string? Telefono { get; set; }

        [StringLength(100)]
        [Column("correo")]
        public string? Correo { get; set; }

        // Clave foránea
        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        // Relación Uno a Uno
        [ForeignKey("IdUsuario")]
        public virtual Usuario Usuario { get; set; } = null!;

        public virtual ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    }
}
