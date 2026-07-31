using Laboratorio_Ordenes_Produccion_Procesos.Data;
using Laboratorio_Ordenes_Produccion_Procesos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laboratorio_Ordenes_Produccion_Procesos.Controllers
{
    public class ProcesosController : Controller
    {
        private readonly AppDbContext _contexto;

        public ProcesosController(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<IActionResult> Index(string? busqueda, bool soloActivos = false)
        {
            var consulta = _contexto.Procesos
                .AsNoTracking()
                .Include(p => p.OrdenesProcesos)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var termino = busqueda.Trim();
                consulta = consulta.Where(p => p.Nombre.Contains(termino) || p.Descripcion.Contains(termino));
            }

            if (soloActivos)
            {
                consulta = consulta.Where(p => p.Activo);
            }

            ViewData["Busqueda"] = busqueda;
            ViewData["SoloActivos"] = soloActivos;

            return View(await consulta.OrderBy(p => p.Nombre).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var proceso = await _contexto.Procesos
                .AsNoTracking()
                .Include(p => p.OrdenesProcesos)
                    .ThenInclude(op => op.OrdenProduccion)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (proceso is null)
            {
                return NotFound();
            }

            return View(proceso);
        }

        public IActionResult Create()
        {
            return View(new ProcesoFabricacion());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Descripcion,DuracionEstimadaHoras,Activo")] ProcesoFabricacion proceso)
        {
            await ValidarNombreDuplicadoAsync(proceso);

            if (!ModelState.IsValid)
            {
                return View(proceso);
            }

            proceso.Nombre = proceso.Nombre.Trim();
            proceso.Descripcion = proceso.Descripcion.Trim();

            _contexto.Add(proceso);
            await _contexto.SaveChangesAsync();

            TempData["Exito"] = $"El proceso \"{proceso.Nombre}\" se registró correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var proceso = await _contexto.Procesos.FindAsync(id);

            if (proceso is null)
            {
                return NotFound();
            }

            return View(proceso);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion,DuracionEstimadaHoras,Activo")] ProcesoFabricacion proceso)
        {
            if (id != proceso.Id)
            {
                return NotFound();
            }

            await ValidarNombreDuplicadoAsync(proceso);

            if (!ModelState.IsValid)
            {
                return View(proceso);
            }

            proceso.Nombre = proceso.Nombre.Trim();
            proceso.Descripcion = proceso.Descripcion.Trim();

            try
            {
                _contexto.Update(proceso);
                await _contexto.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _contexto.Procesos.AnyAsync(p => p.Id == proceso.Id))
                {
                    return NotFound();
                }

                throw;
            }

            TempData["Exito"] = $"El proceso \"{proceso.Nombre}\" se actualizó correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var proceso = await _contexto.Procesos
                .AsNoTracking()
                .Include(p => p.OrdenesProcesos)
                    .ThenInclude(op => op.OrdenProduccion)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (proceso is null)
            {
                return NotFound();
            }

            return View(proceso);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proceso = await _contexto.Procesos
                .Include(p => p.OrdenesProcesos)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (proceso is null)
            {
                return NotFound();
            }

            // La regla de negocio exige que una orden nunca quede sin procesos, por eso
            // un proceso en uso solo puede desactivarse, no eliminarse.
            if (proceso.OrdenesProcesos.Count > 0)
            {
                TempData["Error"] = $"No se puede eliminar el proceso \"{proceso.Nombre}\" porque está asociado a " +
                                    $"{proceso.OrdenesProcesos.Count} orden(es) de producción. Desactívelo si ya no desea utilizarlo.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            _contexto.Procesos.Remove(proceso);
            await _contexto.SaveChangesAsync();

            TempData["Exito"] = $"El proceso \"{proceso.Nombre}\" se eliminó correctamente.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Regla de negocio: no se permiten dos procesos con el mismo nombre, sin distinguir
        /// mayusculas. El indice unico de la base lo respalda con la colacion NOCASE.
        /// </summary>
        private async Task ValidarNombreDuplicadoAsync(ProcesoFabricacion proceso)
        {
            if (string.IsNullOrWhiteSpace(proceso.Nombre))
            {
                return;
            }

            var nombre = proceso.Nombre.Trim().ToLower();

            var existe = await _contexto.Procesos
                .AnyAsync(p => p.Id != proceso.Id && p.Nombre.ToLower() == nombre);

            if (existe)
            {
                ModelState.AddModelError(nameof(ProcesoFabricacion.Nombre),
                    $"Ya existe un proceso de fabricación registrado con el nombre \"{proceso.Nombre.Trim()}\".");
            }
        }
    }
}
