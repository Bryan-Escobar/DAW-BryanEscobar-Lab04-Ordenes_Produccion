using System.ComponentModel.DataAnnotations;

namespace Laboratorio_Ordenes_Produccion_Procesos.ViewModels
{
    /// <summary>
    /// Fila del listado de casillas de verificación usado para asociar procesos a una orden.
    /// </summary>
    public class ProcesoSeleccionItem
    {
        public int ProcesoFabricacionId { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public double DuracionEstimadaHoras { get; set; }

        [Display(Name = "Seleccionado")]
        public bool Seleccionado { get; set; }

        [Range(1, 100, ErrorMessage = "La secuencia debe estar entre {1} y {2}.")]
        [Display(Name = "Secuencia")]
        public int Secuencia { get; set; } = 1;

        /// <summary>
        /// Solo informativo en el formulario: el avance se modifica desde el detalle de la orden.
        /// </summary>
        public bool Completado { get; set; }
    }
}
