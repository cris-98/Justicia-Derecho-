using System.ComponentModel.DataAnnotations;

namespace JUSTICIA___DERECHO.Models
{
    public class HistorialCambio
    {
        public int IdHistorial { get; set; }

        [Required]
        [Display(Name = "ID Registro")]
        public int IdRegistro { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Campo Modificado")]
        public string CampoModificado { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Valor Anterior")]
        public string? ValorAnterior { get; set; }

        [StringLength(500)]
        [Display(Name = "Valor Nuevo")]
        public string? ValorNuevo { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Usuario")]
        public string UsuarioModificacion { get; set; } = string.Empty;

        [Display(Name = "Fecha de Modificación")]
        public DateTime FechaModificacion { get; set; } = DateTime.Now;

        // Propiedades adicionales del caso (se llenan desde JOIN)
        public string? NumeroCaso { get; set; }
        public string? Patrocinado { get; set; }
        public string? Abogado { get; set; }

        // Propiedad calculada para mostrar el cambio de forma legible
        public string DescripcionCambio
        {
            get
            {
                if (string.IsNullOrEmpty(ValorAnterior))
                {
                    return $"{CampoModificado}: {ValorNuevo}";
                }
                return $"{CampoModificado}: {ValorAnterior} → {ValorNuevo}";
            }
        }
    }
}
