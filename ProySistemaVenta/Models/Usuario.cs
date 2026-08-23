using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProySistemaVenta.Models
{
    [Table("TB_USUARIO")]
    public class Usuario
    {
        [Key]
        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [StringLength(30)]
        [Column("usuario")]
        public string UsuarioLogin { get; set; } = null!;

        [Required]
        [StringLength(100)]
        [Column("clave")]
        public string Clave { get; set; } = null!;

        [Required]
        [StringLength(100)]
        [Column("nombre_completo")]
        public string NombreCompleto { get; set; } = null!;

        [Required]
        [StringLength(20)]
        [Column("rol")]
        public string Rol { get; set; } = null!;

        [Required]
        [StringLength(20)]
        [Column("estado")]
        public string Estado { get; set; } = null!;

        public virtual AsesorVentas? Asesor { get; set; }
    }
}