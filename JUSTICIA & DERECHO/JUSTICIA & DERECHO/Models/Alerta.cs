using System.ComponentModel.DataAnnotations;

namespace JUSTICIA___DERECHO.Models
{
    public class Alerta
    {
        public int IdAlerta { get; set; }

        [Required]
        [Display(Name = "ID Registro")]
        public int IdRegistro { get; set; }

        [Required(ErrorMessage = "El tipo de alerta es obligatorio")]
        [StringLength(50)]
        [Display(Name = "Tipo de Alerta")]
        public string TipoAlerta { get; set; } = string.Empty;

        [Required(ErrorMessage = "El mensaje es obligatorio")]
        [StringLength(500)]
        [Display(Name = "Mensaje")]
        public string Mensaje { get; set; } = string.Empty;

        [Display(Name = "Fecha de Alerta")]
        public DateTime FechaAlerta { get; set; } = DateTime.Now;

        [Display(Name = "Leída")]
        public bool Leida { get; set; } = false;

        [Required]
        [StringLength(150)]
        [Display(Name = "Usuario Destino")]
        public string UsuarioDestino { get; set; } = string.Empty;

        // Datos adicionales del caso (se llenan desde el JOIN)
        public string? NumeroCaso { get; set; }
        public string? Patrocinado { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public string? Estado { get; set; }
    }
}
