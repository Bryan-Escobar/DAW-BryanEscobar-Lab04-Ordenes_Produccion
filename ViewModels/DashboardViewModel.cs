using Laboratorio_Ordenes_Produccion_Procesos.Models;

namespace Laboratorio_Ordenes_Produccion_Procesos.ViewModels
{
    /// <summary>
    /// Resumen que alimenta el panel de la página principal.
    /// </summary>
    public class DashboardViewModel
    {
        public int TotalOrdenes { get; set; }

        public int OrdenesPendientes { get; set; }

        public int OrdenesEnProceso { get; set; }

        public int OrdenesCompletadas { get; set; }

        public int OrdenesCanceladas { get; set; }

        public int TotalProcesos { get; set; }

        public int ProcesosActivos { get; set; }

        public int ParesEnProduccion { get; set; }

        public int AvancePromedio { get; set; }

        public List<OrdenProduccion> ProximasAVencer { get; set; } = new();

        public List<OrdenProduccion> UltimasOrdenes { get; set; } = new();

        public bool SinDatos => TotalOrdenes == 0 && TotalProcesos == 0;
    }
}
