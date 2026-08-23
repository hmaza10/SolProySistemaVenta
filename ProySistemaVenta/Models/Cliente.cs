using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProySistemaVenta.Models
{
    [Table("TB_CLIENTE")]
    public class Cliente
    {
        [Key]
        [Column("id_cliente")]
        public int IdCliente { get; set; }

        [Required]
        [StringLength(8)]
        [Column("dni")]
        public string Dni { get; set; } = null!;

        [Required]
        [StringLength(100)]
        [Column("nombres")]
        public string Nombres { get; set; } = null!;

        [Required]
        [StringLength(100)]
        [Column("apellidos")]
        public string Apellidos { get; set; } = null!;

        [StringLength(20)]
        [Column("telefono")]
        public string? Telefono { get; set; }

        [StringLength(100)]
        [Column("correo")]
        public string? Correo { get; set; }

        [StringLength(150)]
        [Column("direccion")]
        public string? Direccion { get; set; }

        [Required]
        [StringLength(20)]
        [Column("estado")]
        public string Estado { get; set; } = null!;
    }
}