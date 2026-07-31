using System.Diagnostics;
using Laboratorio_Ordenes_Produccion_Procesos.Data;
using Laboratorio_Ordenes_Produccion_Procesos.Models;
using Laboratorio_Ordenes_Produccion_Procesos.Models.Enums;
using Laboratorio_Ordenes_Produccion_Procesos.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laboratorio_Ordenes_Produccion_Procesos.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _contexto;

        public HomeController(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<IActionResult> Index()
        {
            var ordenes = await _contexto.Ordenes
                .AsNoTracking()
                .Include(o => o.OrdenesProcesos)
                .ToListAsync();

            var activas = ordenes
                .Where(o => o.Estado != EstadoOrden.Completada && o.Estado != EstadoOrden.Cancelada)
                .ToList();

            var modelo = new DashboardViewModel
            {
                TotalOrdenes = ordenes.Count,
                OrdenesPendientes = ordenes.Count(o => o.Estado == EstadoOrden.Pendiente),
                OrdenesEnProceso = ordenes.Count(o => o.Estado == EstadoOrden.EnProceso),
                OrdenesCompletadas = ordenes.Count(o => o.Estado == EstadoOrden.Completada),
                OrdenesCanceladas = ordenes.Count(o => o.Estado == EstadoOrden.Cancelada),
                TotalProcesos = await _contexto.Procesos.CountAsync(),
                ProcesosActivos = await _contexto.Procesos.CountAsync(p => p.Activo),
                ParesEnProduccion = activas.Sum(o => o.Cantidad),
                AvancePromedio = ordenes.Count == 0
                    ? 0
                    : (int)Math.Round(ordenes.Average(o => o.PorcentajeAvance)),
                ProximasAVencer = activas
                    .OrderBy(o => o.FechaEntregaEstimada)
                    .Take(5)
                    .ToList(),
                UltimasOrdenes = ordenes
                    .OrderByDescending(o => o.Id)
                    .Take(5)
                    .ToList()
            };

            return View(modelo);
        }

        public IActionResult Acerca()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
