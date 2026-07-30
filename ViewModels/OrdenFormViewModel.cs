using System.ComponentModel.DataAnnotations;
using Laboratorio_Ordenes_Produccion_Procesos.Models.Enums;

namespace Laboratorio_Ordenes_Produccion_Procesos.ViewModels
{
    /// <summary>
    /// Modelo del formulario de alta y edición de órdenes. Combina los datos de la orden
    /// con la lista de procesos disponibles para asociarlos mediante casillas de verificación.
    /// </summary>
    public class OrdenFormViewModel : IValidatableObject
    {
        public int Id { get; set; }

        /// <summary>
        /// Se genera automáticamente al crear la orden, por eso no se valida como obligatorio.
        /// </summary>
        [Display(Name = "Código")]
        public string? Codigo { get; set; }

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

        [Display(Name = "Procesos de fabricación")]
        public List<ProcesoSeleccionItem> Procesos { get; set; } = new();

        public bool EsEdicion => Id > 0;

        public IEnumerable<ProcesoSeleccionItem> Seleccionados => Procesos.Where(p => p.Seleccionado);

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

            var seleccionados = Seleccionados.ToList();

            if (seleccionados.Count == 0)
            {
                yield return new ValidationResult(
                    "Debe asociar al menos un proceso de fabricación a la orden.",
                    new[] { nameof(Procesos) });
            }

            var duplicados = seleccionados
                .GroupBy(p => p.ProcesoFabricacionId)
                .Where(g => g.Count() > 1)
                .Select(g => g.First().Nombre)
                .ToList();

            if (duplicados.Count > 0)
            {
                yield return new ValidationResult(
                    $"No se puede repetir el mismo proceso en la orden: {string.Join(", ", duplicados)}.",
                    new[] { nameof(Procesos) });
            }
        }
    }
}
