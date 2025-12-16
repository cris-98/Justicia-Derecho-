using System.ComponentModel.DataAnnotations;

namespace JUSTICIA___DERECHO.Models
{
    public class DocumentoAdjunto
    {
        public int IdDocumento { get; set; }

        [Required]
        [Display(Name = "ID Registro")]
        public int IdRegistro { get; set; }

        [Required(ErrorMessage = "El nombre del archivo es obligatorio")]
        [StringLength(255)]
        [Display(Name = "Nombre del Archivo")]
        public string NombreArchivo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La ruta del archivo es obligatoria")]
        [StringLength(500)]
        [Display(Name = "Enlace del Documento")]
        [DataType(DataType.Url)]
        public string RutaArchivo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El tipo de documento es obligatorio")]
        [StringLength(50)]
        [Display(Name = "Tipo de Documento")]
        public string TipoDocumento { get; set; } = string.Empty;

        [Display(Name = "Tamaño (Bytes)")]
        public long TamanoBytes { get; set; } = 0;

        [Display(Name = "Fecha de Carga")]
        public DateTime FechaCarga { get; set; } = DateTime.Now;

        [Required]
        [StringLength(50)]
        [Display(Name = "Usuario de Carga")]
        public string UsuarioCarga { get; set; } = string.Empty;
    }
}
