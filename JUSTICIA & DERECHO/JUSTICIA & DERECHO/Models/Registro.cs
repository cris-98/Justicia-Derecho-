using System.ComponentModel.DataAnnotations;

namespace JUSTICIA___DERECHO.Models
{
    public class Registro
    {
        public int IdRegistro { get; set; }

        [Required(ErrorMessage = "El abogado es obligatorio")]
        [StringLength(150)]
        [Display(Name = "Abogado")]
        public string Abogado { get; set; } = string.Empty;

        [Required(ErrorMessage = "El patrocinado es obligatorio")]
        [StringLength(150)]
        [Display(Name = "Patrocinado")]
        public string Patrocinado { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de caso es obligatorio")]
        [StringLength(50)]
        [Display(Name = "Número de Caso")]
        public string NumeroCaso { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de ingreso es obligatoria")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Ingreso")]
        public DateTime FechaIngreso { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "La fecha de vencimiento es obligatoria")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Vencimiento")]
        public DateTime FechaVencimiento { get; set; }

        [Required(ErrorMessage = "El tipo de caso es obligatorio")]
        [StringLength(100)]
        [Display(Name = "Tipo de Caso")]
        public string TipoCaso { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dependencia es obligatoria")]
        [StringLength(20)]
        [Display(Name = "Dependencia")]
        public string Dependencia { get; set; } = string.Empty; // COMISARIA o FISCALIA

        [StringLength(200)]
        [Display(Name = "Descripción")]
        public string? OpcionLlenado { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = "Pendiente"; // Pendiente, En Proceso, Finalizado

        [Required]
        [StringLength(50)]
        [Display(Name = "Usuario de Registro")]
        public string UsuarioRegistro { get; set; } = string.Empty;

        [Display(Name = "Fecha de Registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Display(Name = "Fecha de Actualización")]
        public DateTime? FechaActualizacion { get; set; }

        // Propiedades calculadas (no están en BD)
        public int DiasRestantes => (FechaVencimiento - DateTime.Now).Days;

        public string NivelUrgencia
        {
            get
            {
                if (DiasRestantes < 0) return "Vencido";
                if (DiasRestantes <= 7) return "Urgente";
                if (DiasRestantes <= 30) return "Próximo";
                return "Normal";
            }
        }

        public string ColorUrgencia
        {
            get
            {
                return NivelUrgencia switch
                {
                    "Vencido" => "danger",
                    "Urgente" => "warning",
                    "Próximo" => "info",
                    _ => "success"
                };
            }
        }

        // Para almacenar seguimientos y documentos cuando se consulte el detalle
        public List<Seguimiento>? Seguimientos { get; set; }
        public List<DocumentoAdjunto>? Documentos { get; set; }
    }
}
