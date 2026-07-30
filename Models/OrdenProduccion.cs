using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Laboratorio_Ordenes_Produccion_Procesos.Models.Enums;

namespace Laboratorio_Ordenes_Produccion_Procesos.Models
{
    /// <summary>
    /// Orden de producción de calzado. Debe recorrer uno o varios procesos de fabricación.
    /// </summary>
    public class OrdenProduccion : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El código de la orden es obligatorio.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "El código debe tener entre {2} y {1} caracteres.")]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "El producto debe tener entre {2} y {1} caracteres.")]
        [Display(Name = "Producto")]
        public string Producto { get; set; } = string.Empty;

        [Range(1, 1000000, ErrorMessage = "La cantidad a producir debe ser mayor que cero.")]
        [Display(Name = "Cantidad a producir")]
        public int Cantidad { get; set; } = 1;

        [Required(ErrorMessage = "La fecha de emisión es obligatoria.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Fecha de emisión")]
        public DateTime FechaEmision { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "La fecha de entrega estimada es obligatoria.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Fecha de entrega estimada")]
        public DateTime FechaEntregaEstimada { get; set; } = DateTime.Today.AddDays(7);

        [Required(ErrorMessage = "El responsable es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El responsable debe tener entre {2} y {1} caracteres.")]
        [Display(Name = "Responsable")]
        public string Responsable { get; set; } = string.Empty;

        [Display(Name = "Estado")]
        public EstadoOrden Estado { get; set; } = EstadoOrden.Pendiente;

        [StringLength(500, ErrorMessage = "Las observaciones no pueden superar los {1} caracteres.")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Observaciones")]
        public string? Observaciones { get; set; }

        public ICollection<OrdenProceso> OrdenesProcesos { get; set; } = new List<OrdenProceso>();

        [NotMapped]
        [Display(Name = "Procesos asociados")]
        public int TotalProcesos => OrdenesProcesos?.Count ?? 0;

        [NotMapped]
        [Display(Name = "Procesos completados")]
        public int ProcesosCompletados => OrdenesProcesos?.Count(op => op.Completado) ?? 0;

        [NotMapped]
        [Display(Name = "Avance")]
        public int PorcentajeAvance =>
            TotalProcesos == 0 ? 0 : (int)Math.Round(ProcesosCompletados * 100d / TotalProcesos);

        /// <summary>
        /// Estado que corresponde a la orden según sus procesos completados.
        /// Una orden cancelada conserva su estado sin importar el avance.
        /// </summary>
        public EstadoOrden CalcularEstadoSegunAvance()
        {
            if (Estado == EstadoOrden.Cancelada)
            {
                return EstadoOrden.Cancelada;
            }

            if (TotalProcesos > 0 && ProcesosCompletados == TotalProcesos)
            {
                return EstadoOrden.Completada;
            }

            return ProcesosCompletados > 0 ? EstadoOrden.EnProceso : EstadoOrden.Pendiente;
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var limiteInferior = new DateTime(2000, 1, 1);
            var limiteSuperior = DateTime.Today.AddYears(10);

            if (FechaEmision.Date < limiteInferior || FechaEmision.Date > limiteSuperior)
            {
                yield return new ValidationResult(
                    "La fecha de emisión debe estar entre el año 2000 y los próximos 10 años.",
                    new[] { nameof(FechaEmision) });
            }

            if (FechaEntregaEstimada.Date < limiteInferior || FechaEntregaEstimada.Date > limiteSuperior)
            {
                yield return new ValidationResult(
                    "La fecha de entrega estimada debe estar entre el año 2000 y los próximos 10 años.",
                    new[] { nameof(FechaEntregaEstimada) });
            }

            if (FechaEntregaEstimada.Date < FechaEmision.Date)
            {
                yield return new ValidationResult(
                    "La fecha de entrega estimada no puede ser anterior a la fecha de emisión.",
                    new[] { nameof(FechaEntregaEstimada) });
            }
        }
    }
}
