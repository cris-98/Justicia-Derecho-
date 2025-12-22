using System.ComponentModel.DataAnnotations;

namespace JUSTICIA___DERECHO.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio")]
        [Display(Name = "Usuario")]
        public string UsuarioLogin { get; set; } = string.Empty; // Mapea a columna 'Usuario'

        /*[Required(ErrorMessage = "La contraseña es obligatoria")]*/
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Confirmar Contraseña")]
        [DataType(DataType.Password)]
        public string? ConfirmarPassword { get; set; }

        [Display(Name = "Contraseña Actual")]
        [DataType(DataType.Password)]
        public string? PasswordActual { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "Email no válido")]
        public string Email { get; set; } = string.Empty;

        public string Rol { get; set; } = "Usuario";
        public bool Activo { get; set; } = true;
        public DateTime FechaCreacion { get; set; }
        public DateTime? UltimoAcceso { get; set; }

        // Propiedad calculada para mostrar el estado
        public string EstadoTexto => Activo ? "Activo" : "Inactivo";

        public string EstadoColor => Activo ? "success" : "danger";
    }
}

