using System.ComponentModel.DataAnnotations;

namespace JUSTICIA___DERECHO.Models
{
    public class Seguimiento
    {
        public int IdSeguimiento { get; set; }

        [Required]
        [Display(Name = "ID Registro")]
        public int IdRegistro { get; set; }

        [Required]
        [Display(Name = "Número de Seguimiento")]
        public int NumeroSeguimiento { get; set; }

        [Required]
        [Display(Name = "Fecha de Seguimiento")]
        public DateTime FechaSeguimiento { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El tipo de movimiento es obligatorio")]
        [StringLength(100)]
        [Display(Name = "Tipo de Movimiento")]
        public string TipoMovimiento { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Usuario de Registro")]
        public string UsuarioRegistro { get; set; } = string.Empty;
    }
}
