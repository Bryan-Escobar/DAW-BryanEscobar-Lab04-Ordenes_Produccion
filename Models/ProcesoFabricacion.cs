using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Laboratorio_Ordenes_Produccion_Procesos.Models
{
    /// <summary>
    /// Etapa del proceso productivo (corte, costura, ensamblado, etc.).
    /// Un mismo proceso puede formar parte de múltiples órdenes de producción.
    /// </summary>
    public class ProcesoFabricacion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del proceso es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre {2} y {1} caracteres.")]
        [Display(Name = "Nombre del proceso")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "La descripción debe tener entre {2} y {1} caracteres.")]
        [Display(Name = "Descripción")]
        [DataType(DataType.MultilineText)]
        public string Descripcion { get; set; } = string.Empty;

        [Range(0.1, 1000, ErrorMessage = "La duración estimada debe ser mayor que cero y no mayor a {2} horas.")]
        [Display(Name = "Duración estimada (horas)")]
        [DisplayFormat(DataFormatString = "{0:0.##}", ApplyFormatInEditMode = true)]
        public double DuracionEstimadaHoras { get; set; } = 1;

        [Display(Name = "Proceso activo")]
        public bool Activo { get; set; } = true;

        public ICollection<OrdenProceso> OrdenesProcesos { get; set; } = new List<OrdenProceso>();

        [NotMapped]
        [Display(Name = "Órdenes que lo utilizan")]
        public int TotalOrdenes => OrdenesProcesos?.Count ?? 0;
    }
}
