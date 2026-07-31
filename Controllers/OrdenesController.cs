using Laboratorio_Ordenes_Produccion_Procesos.Data;
using Laboratorio_Ordenes_Produccion_Procesos.Models;
using Laboratorio_Ordenes_Produccion_Procesos.Models.Enums;
using Laboratorio_Ordenes_Produccion_Procesos.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laboratorio_Ordenes_Produccion_Procesos.Controllers
{
    public class OrdenesController : Controller
    {
        private readonly AppDbContext _contexto;

        public OrdenesController(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<IActionResult> Index(string? busqueda, EstadoOrden? estado)
        {
            var consulta = _contexto.Ordenes
                .AsNoTracking()
                .Include(o => o.OrdenesProcesos)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var termino = busqueda.Trim();
                consulta = consulta.Where(o => o.Codigo.Contains(termino)
                                            || o.Producto.Contains(termino)
                                            || o.Responsable.Contains(termino));
            }

            if (estado.HasValue)
            {
                consulta = consulta.Where(o => o.Estado == estado.Value);
            }

            ViewData["Busqueda"] = busqueda;
            ViewData["Estado"] = estado;

            var ordenes = await consulta
                .OrderByDescending(o => o.FechaEmision)
                .ThenBy(o => o.Codigo)
                .ToListAsync();

            return View(ordenes);
        }

        public async Task<IActionResult> Details(int? id)
        {
            var orden = await CargarOrdenCompletaAsync(id, seguimiento: false);

            if (orden is null)
            {
                return NotFound();
            }

            return View(orden);
        }

        public async Task<IActionResult> Create()
        {
            var modelo = new OrdenFormViewModel
            {
                Codigo = await GenerarCodigoAsync()
            };

            await RellenarProcesosAsync(modelo);

            if (modelo.Procesos.Count == 0)
            {
                TempData["Info"] = "Primero debe registrar al menos un proceso de fabricación activo para poder crear órdenes.";
                return RedirectToAction("Index", "Procesos");
            }

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrdenFormViewModel modelo)
        {
            await ValidarProcesosSeleccionadosAsync(modelo);

            if (!ModelState.IsValid)
            {
                await RellenarProcesosAsync(modelo);
                modelo.Codigo ??= await GenerarCodigoAsync();
                return View(modelo);
            }

            var orden = new OrdenProduccion
            {
                Codigo = await GenerarCodigoAsync(),
                Producto = modelo.Producto.Trim(),
                Cantidad = modelo.Cantidad,
                FechaEmision = modelo.FechaEmision.Date,
                FechaEntregaEstimada = modelo.FechaEntregaEstimada.Date,
                Responsable = modelo.Responsable.Trim(),
                Observaciones = string.IsNullOrWhiteSpace(modelo.Observaciones) ? null : modelo.Observaciones.Trim(),
                Estado = EstadoOrden.Pendiente
            };

            var secuencia = 1;
            foreach (var seleccionado in modelo.Seleccionados.OrderBy(p => p.Secuencia).ThenBy(p => p.Nombre))
            {
                orden.OrdenesProcesos.Add(new OrdenProceso
                {
                    ProcesoFabricacionId = seleccionado.ProcesoFabricacionId,
                    Secuencia = secuencia++
                });
            }

            _contexto.Add(orden);
            await _contexto.SaveChangesAsync();

            TempData["Exito"] = $"La orden {orden.Codigo} se creó correctamente con {orden.OrdenesProcesos.Count} proceso(s) asociado(s).";
            return RedirectToAction(nameof(Details), new { id = orden.Id });
        }

        public async Task<IActionResult> Edit(int? id)
        {
            var orden = await CargarOrdenCompletaAsync(id, seguimiento: false);

            if (orden is null)
            {
                return NotFound();
            }

            var modelo = new OrdenFormViewModel
            {
                Id = orden.Id,
                Codigo = orden.Codigo,
                Producto = orden.Producto,
                Cantidad = orden.Cantidad,
                FechaEmision = orden.FechaEmision,
                FechaEntregaEstimada = orden.FechaEntregaEstimada,
                Responsable = orden.Responsable,
                Estado = orden.Estado,
                Observaciones = orden.Observaciones
            };

            await RellenarProcesosAsync(modelo, orden);

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, OrdenFormViewModel modelo)
        {
            if (id != modelo.Id)
            {
                return NotFound();
            }

            var orden = await CargarOrdenCompletaAsync(id, seguimiento: true);

            if (orden is null)
            {
                return NotFound();
            }

            await ValidarProcesosSeleccionadosAsync(modelo);

            if (!ModelState.IsValid)
            {
                await RellenarProcesosAsync(modelo, orden);
                return View(modelo);
            }

            orden.Producto = modelo.Producto.Trim();
            orden.Cantidad = modelo.Cantidad;
            orden.FechaEmision = modelo.FechaEmision.Date;
            orden.FechaEntregaEstimada = modelo.FechaEntregaEstimada.Date;
            orden.Responsable = modelo.Responsable.Trim();
            orden.Observaciones = string.IsNullOrWhiteSpace(modelo.Observaciones) ? null : modelo.Observaciones.Trim();

            SincronizarProcesos(orden, modelo);

            // Una orden marcada como cancelada conserva ese estado; el resto se deduce del avance.
            orden.Estado = modelo.Estado == EstadoOrden.Cancelada ? EstadoOrden.Cancelada : EstadoOrden.Pendiente;
            orden.Estado = orden.CalcularEstadoSegunAvance();

            await _contexto.SaveChangesAsync();

            TempData["Exito"] = $"La orden {orden.Codigo} se actualizó correctamente.";
            return RedirectToAction(nameof(Details), new { id = orden.Id });
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var orden = await CargarOrdenCompletaAsync(id, seguimiento: false);

            if (orden is null)
            {
                return NotFound();
            }

            return View(orden);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var orden = await _contexto.Ordenes
                .Include(o => o.OrdenesProcesos)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (orden is null)
            {
                return NotFound();
            }

            // Las filas de OrdenesProcesos se eliminan en cascada junto con la orden.
            _contexto.Ordenes.Remove(orden);
            await _contexto.SaveChangesAsync();

            TempData["Exito"] = $"La orden {orden.Codigo} se eliminó correctamente.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Marca o desmarca un proceso de la orden y recalcula el estado general segun el avance.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleProceso(int ordenId, int procesoId)
        {
            var orden = await CargarOrdenCompletaAsync(ordenId, seguimiento: true);

            if (orden is null)
            {
                return NotFound();
            }

            var relacion = orden.OrdenesProcesos.FirstOrDefault(op => op.ProcesoFabricacionId == procesoId);

            if (relacion is null)
            {
                return NotFound();
            }

            relacion.Completado = !relacion.Completado;
            relacion.FechaCompletado = relacion.Completado ? DateTime.Today : null;

            orden.Estado = orden.CalcularEstadoSegunAvance();

            await _contexto.SaveChangesAsync();

            var nombreProceso = relacion.ProcesoFabricacion?.Nombre ?? "El proceso";
            TempData["Exito"] = relacion.Completado
                ? $"{nombreProceso} se marcó como completado. La orden lleva un {orden.PorcentajeAvance} % de avance."
                : $"{nombreProceso} volvió a quedar pendiente. La orden lleva un {orden.PorcentajeAvance} % de avance.";

            return RedirectToAction(nameof(Details), new { id = ordenId });
        }

        private async Task<OrdenProduccion?> CargarOrdenCompletaAsync(int? id, bool seguimiento)
        {
            if (id is null)
            {
                return null;
            }

            var consulta = _contexto.Ordenes
                .Include(o => o.OrdenesProcesos)
                    .ThenInclude(op => op.ProcesoFabricacion)
                .AsQueryable();

            if (!seguimiento)
            {
                consulta = consulta.AsNoTracking();
            }

            return await consulta.FirstOrDefaultAsync(o => o.Id == id);
        }

        /// <summary>
        /// Genera el siguiente codigo correlativo con el formato OP-0001.
        /// </summary>
        private async Task<string> GenerarCodigoAsync()
        {
            var codigos = await _contexto.Ordenes
                .AsNoTracking()
                .Select(o => o.Codigo)
                .ToListAsync();

            var ultimo = codigos
                .Select(codigo =>
                {
                    var numero = codigo.Replace("OP-", string.Empty, StringComparison.OrdinalIgnoreCase);
                    return int.TryParse(numero, out var valor) ? valor : 0;
                })
                .DefaultIfEmpty(0)
                .Max();

            return $"OP-{ultimo + 1:0000}";
        }

        /// <summary>
        /// Carga los procesos disponibles y conserva lo que el usuario habia seleccionado.
        /// Los procesos inactivos solo aparecen si la orden ya los tenia asociados.
        /// </summary>
        private async Task RellenarProcesosAsync(OrdenFormViewModel modelo, OrdenProduccion? orden = null)
        {
            var seleccionPrevia = modelo.Procesos
                .Where(p => p.Seleccionado)
                .ToDictionary(p => p.ProcesoFabricacionId, p => p.Secuencia);

            var yaAsociados = orden?.OrdenesProcesos
                .ToDictionary(op => op.ProcesoFabricacionId, op => op) ?? new Dictionary<int, OrdenProceso>();

            var procesos = await _contexto.Procesos
                .AsNoTracking()
                .Where(p => p.Activo || yaAsociados.Keys.Contains(p.Id))
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            modelo.Procesos = procesos.Select(proceso =>
            {
                var estabaAsociado = yaAsociados.TryGetValue(proceso.Id, out var relacion);
                var seleccionadoEnFormulario = seleccionPrevia.TryGetValue(proceso.Id, out var secuenciaEnviada);

                return new ProcesoSeleccionItem
                {
                    ProcesoFabricacionId = proceso.Id,
                    Nombre = proceso.Nombre,
                    Descripcion = proceso.Descripcion,
                    DuracionEstimadaHoras = proceso.DuracionEstimadaHoras,
                    Seleccionado = seleccionadoEnFormulario || (seleccionPrevia.Count == 0 && estabaAsociado),
                    Secuencia = seleccionadoEnFormulario
                        ? secuenciaEnviada
                        : relacion?.Secuencia ?? 1,
                    Completado = relacion?.Completado ?? false
                };
            }).ToList();
        }

        /// <summary>
        /// Comprueba que los procesos marcados existan realmente y esten disponibles.
        /// </summary>
        private async Task ValidarProcesosSeleccionadosAsync(OrdenFormViewModel modelo)
        {
            var idsSeleccionados = modelo.Seleccionados
                .Select(p => p.ProcesoFabricacionId)
                .Distinct()
                .ToList();

            if (idsSeleccionados.Count == 0)
            {
                return;
            }

            var idsValidos = await _contexto.Procesos
                .Where(p => idsSeleccionados.Contains(p.Id))
                .Select(p => p.Id)
                .ToListAsync();

            if (idsValidos.Count != idsSeleccionados.Count)
            {
                ModelState.AddModelError(nameof(OrdenFormViewModel.Procesos),
                    "Alguno de los procesos seleccionados ya no existe. Actualice la página e inténtelo de nuevo.");
            }
        }

        /// <summary>
        /// Ajusta las filas de la tabla intermedia conservando el avance de los procesos
        /// que ya estaban asociados a la orden.
        /// </summary>
        private void SincronizarProcesos(OrdenProduccion orden, OrdenFormViewModel modelo)
        {
            var seleccionados = modelo.Seleccionados
                .OrderBy(p => p.Secuencia)
                .ThenBy(p => p.Nombre)
                .ToList();

            var idsSeleccionados = seleccionados.Select(p => p.ProcesoFabricacionId).ToHashSet();

            var aEliminar = orden.OrdenesProcesos
                .Where(op => !idsSeleccionados.Contains(op.ProcesoFabricacionId))
                .ToList();

            if (aEliminar.Count > 0)
            {
                _contexto.OrdenesProcesos.RemoveRange(aEliminar);

                foreach (var relacion in aEliminar)
                {
                    orden.OrdenesProcesos.Remove(relacion);
                }
            }

            var secuencia = 1;
            foreach (var seleccionado in seleccionados)
            {
                var relacion = orden.OrdenesProcesos
                    .FirstOrDefault(op => op.ProcesoFabricacionId == seleccionado.ProcesoFabricacionId);

                if (relacion is null)
                {
                    orden.OrdenesProcesos.Add(new OrdenProceso
                    {
                        OrdenProduccionId = orden.Id,
                        ProcesoFabricacionId = seleccionado.ProcesoFabricacionId,
                        Secuencia = secuencia
                    });
                }
                else
                {
                    relacion.Secuencia = secuencia;
                }

                secuencia++;
            }
        }
    }
}
