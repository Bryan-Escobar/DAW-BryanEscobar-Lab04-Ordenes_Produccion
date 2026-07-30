using System.ComponentModel.DataAnnotations;

namespace Laboratorio_Ordenes_Produccion_Procesos.Models
{
    /// <summary>
    /// Entidad intermedia de la relación muchos a muchos entre orden y proceso.
    /// La clave primaria compuesta (OrdenProduccionId, ProcesoFabricacionId) impide
    /// que un mismo proceso se repita dentro de la misma orden.
    /// </summary>
    public class OrdenProceso
    {
        public int OrdenProduccionId { get; set; }

        public OrdenProduccion? OrdenProduccion { get; set; }

        [Display(Name = "Proceso")]
        public int ProcesoFabricacionId { get; set; }

        public ProcesoFabricacion? ProcesoFabricacion { get; set; }

        [Range(1, 100, ErrorMessage = "La secuencia debe estar entre {1} y {2}.")]
        [Display(Name = "Secuencia")]
        public int Secuencia { get; set; } = 1;

        [Display(Name = "Completado")]
        public bool Completado { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Fecha de finalización")]
        public DateTime? FechaCompletado { get; set; }

        [StringLength(300, ErrorMessage = "Las observaciones no pueden superar los {1} caracteres.")]
        [Display(Name = "Observaciones")]
        public string? Observaciones { get; set; }
    }
}
