using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ERP_UMB.Data;
using ERP_UMB.Models;

namespace ERP_UMB.Controllers
{
    /// <summary>
    /// Historia 3: Registro y gestión de proveedores
    /// Subtareas cubiertas:
    ///   ✅ Creación de la tabla Proveedores (via DbContext)
    ///   ✅ CRUD completo de proveedores
    ///   ✅ Activar / Desactivar proveedor
    ///   ✅ Listado con búsqueda
    ///   ✅ Validación de NIT único
    /// </summary>
    public class ProveedoresController : Controller
    {
        private readonly ErpDbContext _context;

        public ProveedoresController(ErpDbContext context)
        {
            _context = context;
        }

        // ─────────────────────────────────────────────────────────────
        // GET: /Proveedores
        // Criterio: listado con opción de búsqueda
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Index(string? busqueda, string? filtroEstado)
        {
            var query = _context.Proveedores.AsQueryable();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                query = query.Where(p =>
                    p.RazonSocial.Contains(busqueda) ||
                    p.NIT.Contains(busqueda) ||
                    (p.Contacto != null && p.Contacto.Contains(busqueda)) ||
                    (p.Correo   != null && p.Correo.Contains(busqueda)));
            }

            if (filtroEstado == "activos")
                query = query.Where(p => p.Activo);
            else if (filtroEstado == "inactivos")
                query = query.Where(p => !p.Activo);

            ViewBag.Busqueda     = busqueda;
            ViewBag.FiltroEstado = filtroEstado;
            ViewBag.TotalActivos   = await _context.Proveedores.CountAsync(p => p.Activo);
            ViewBag.TotalInactivos = await _context.Proveedores.CountAsync(p => !p.Activo);

            return View(await query.OrderBy(p => p.RazonSocial).ToListAsync());
        }

        // ─────────────────────────────────────────────────────────────
        // GET: /Proveedores/Create
        // ─────────────────────────────────────────────────────────────
        public IActionResult Create()
        {
            return View();
        }

        // ─────────────────────────────────────────────────────────────
        // POST: /Proveedores/Create
        // ─────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Proveedor proveedor)
        {
            // Validar NIT único
            bool nitDuplicado = await _context.Proveedores
                .AnyAsync(p => p.NIT == proveedor.NIT);

            if (nitDuplicado)
                ModelState.AddModelError("NIT", "Ya existe un proveedor registrado con este NIT.");

            if (!ModelState.IsValid)
                return View(proveedor);

            proveedor.FechaRegistro = DateTime.Now;
            _context.Proveedores.Add(proveedor);
            await _context.SaveChangesAsync();

            TempData["Exito"] = $"Proveedor '{proveedor.RazonSocial}' registrado exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────
        // GET: /Proveedores/Edit/5
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Edit(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor == null) return NotFound();
            return View(proveedor);
        }

        // ─────────────────────────────────────────────────────────────
        // POST: /Proveedores/Edit/5
        // ─────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Proveedor proveedor)
        {
            if (id != proveedor.Id) return NotFound();

            bool nitDuplicado = await _context.Proveedores
                .AnyAsync(p => p.NIT == proveedor.NIT && p.Id != id);

            if (nitDuplicado)
                ModelState.AddModelError("NIT", "Otro proveedor ya tiene este NIT.");

            if (!ModelState.IsValid)
                return View(proveedor);

            try
            {
                _context.Update(proveedor);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Proveedor '{proveedor.RazonSocial}' actualizado.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Proveedores.AnyAsync(p => p.Id == id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────
        // POST: /Proveedores/ToggleActivo/5
        // Criterio: activar o desactivar proveedores
        // ─────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActivo(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor == null) return NotFound();

            proveedor.Activo = !proveedor.Activo;
            await _context.SaveChangesAsync();

            string estado = proveedor.Activo ? "activado" : "desactivado";
            TempData["Exito"] = $"Proveedor '{proveedor.RazonSocial}' {estado} exitosamente.";

            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────
        // GET: /Proveedores/Details/5
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Details(int id)
        {
            var proveedor = await _context.Proveedores
                .Include(p => p.Productos)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (proveedor == null) return NotFound();
            return View(proveedor);
        }

        // ─────────────────────────────────────────────────────────────
        // GET: /Proveedores/Delete/5
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Delete(int id)
        {
            var proveedor = await _context.Proveedores
                .Include(p => p.Productos)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (proveedor == null) return NotFound();
            return View(proveedor);
        }

        // POST: /Proveedores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor != null)
            {
                _context.Proveedores.Remove(proveedor);
                await _context.SaveChangesAsync();
                TempData["Exito"] = "Proveedor eliminado.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
