using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProySistemaVenta.Models
{
    [Table("TB_PAGO")]
    public class Pago
    {
        [Key]
        [Column("id_pago")]
        public int IdPago { get; set; }

        [Required]
        [StringLength(30)]
        [Column("metodo_pago")]
        public string MetodoPago { get; set; } = null!;

        [StringLength(20)]
        [Column("tipo_tarjeta")]
        public string? TipoTarjeta { get; set; }

        [StringLength(50)]
        [Column("banco")]
        public string? Banco { get; set; }

        [StringLength(20)]
        [Column("tipo_billetera")]
        public string? TipoBilletera { get; set; }

        [StringLength(50)]
        [Column("numero_operacion")]
        public string? NumeroOperacion { get; set; }

        [Column("numero_cuotas")]
        public int? NumeroCuotas { get; set; }

        [Column("cuota_inicial", TypeName = "decimal(10,2)")]
        public decimal? CuotaInicial { get; set; }

        [Column("monto_cuota", TypeName = "decimal(10,2)")]
        public decimal? MontoCuota { get; set; }

        [Column("plazo_meses")]
        public int? PlazoMeses { get; set; }

        [StringLength(200)]
        [Column("observacion")]
        public string? Observacion { get; set; }

        [Column("id_venta")]
        public int IdVenta { get; set; }

        [ForeignKey("IdVenta")]
        public virtual Venta Venta { get; set; } = null!;


        [NotMapped]
        public string? BancoTarjeta { get; set; }

        [NotMapped]
        public string? BancoTransferencia { get; set; }

        [NotMapped]
        public string? NumeroOperacionBilletera { get; set; }

        [NotMapped]
        public string? NumeroOperacionTransferencia { get; set; }
    }
}