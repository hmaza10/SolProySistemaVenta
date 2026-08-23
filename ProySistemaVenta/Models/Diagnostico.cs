using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProySistemaVenta.Models
{
    [Table("TB_DIAGNOSTICO")]
    public class Diagnostico
    {
        [Key]
        [Column("id_diagnostico")]
        public int IdDiagnostico { get; set; }

        [Required]
        [Column("fecha_diagnostico")]
        public DateTime FechaDiagnostico { get; set; }

        [Required]
        [StringLength(300)]
        [Column("diagnostico")]
        public string DiagnosticoTexto { get; set; } = null!;

        [StringLength(300)]
        [Column("observaciones")]
        public string? Observaciones { get; set; }

        [Required]
        [StringLength(30)]
        [Column("estado")]
        public string Estado { get; set; } = null!;

        [Column("id_garantia")]
        public int IdGarantia { get; set; }

        [ForeignKey("IdGarantia")]
        public virtual Garantia Garantia { get; set; } = null!;
    }
}