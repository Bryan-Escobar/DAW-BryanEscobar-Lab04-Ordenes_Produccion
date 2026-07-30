using System.ComponentModel.DataAnnotations;

namespace Laboratorio_Ordenes_Produccion_Procesos.Models.Enums
{
    public enum EstadoOrden
    {
        [Display(Name = "Pendiente")]
        Pendiente = 0,

        [Display(Name = "En proceso")]
        EnProceso = 1,

        [Display(Name = "Completada")]
        Completada = 2,

        [Display(Name = "Cancelada")]
        Cancelada = 3
    }
}
