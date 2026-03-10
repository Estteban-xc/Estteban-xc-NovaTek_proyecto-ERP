using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ERP_UMB.Data;
using ERP_UMB.Models;

namespace ERP_UMB.Controllers
{
    /// <summary>
    /// Historia 1: Registro de productos con IMEI
    /// Historia 2: Visualizar stock en tiempo real
    /// Subtareas cubiertas:
    ///   ✅ Formulario de registro de productos
    ///   ✅ Validación de IMEI único en lógica de negocio
    ///   ✅ Consulta de stock actualizado
    ///   ✅ Panel de inventario con filtros (categoría/modelo/color)
    ///   ✅ Mensaje de confirmación al guardar
    ///   ✅ Producto queda en inventario automáticamente
    /// </summary>
    public class ProductosController : Controller
    {
        private readonly ErpDbContext _context;

        public ProductosController(ErpDbContext context)
        {
            _context = context;
        }

        // ─────────────────────────────────────────────────────────────
        // GET: /Productos
        // Historia 2: Visualizar stock en tiempo real con filtros
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Index(string? modelo, string? color, string? estado)
        {
            var query = _context.Productos
                .Include(p => p.Proveedor)
                .AsQueryable();

            // Filtros (criterios de aceptación: filtrar por modelo, color, estado)
            if (!string.IsNullOrWhiteSpace(modelo))
                query = query.Where(p => p.Modelo.Contains(modelo));

            if (!string.IsNullOrWhiteSpace(color))
                query = query.Where(p => p.Color != null && p.Color.Contains(color));

            if (!string.IsNullOrWhiteSpace(estado))
            {
                query = estado switch
                {
                    "Agotado"    => query.Where(p => p.Stock == 0),
                    "Stock Bajo" => query.Where(p => p.Stock > 0 && p.Stock <= 3),
                    "Disponible" => query.Where(p => p.Stock > 3),
                    _            => query
                };
            }

            // Pasar filtros activos a la vista
            ViewBag.FiltroModelo = modelo;
            ViewBag.FiltroColor  = color;
            ViewBag.FiltroEstado = estado;

            // Resumen de stock para el dashboard
            var todos = await _context.Productos.ToListAsync();
            ViewBag.TotalProductos = todos.Count;
            ViewBag.TotalAgotados  = todos.Count(p => p.Stock == 0);
            ViewBag.TotalBajos     = todos.Count(p => p.Stock > 0 && p.Stock <= 3);
            ViewBag.StockTotal     = todos.Sum(p => p.Stock);

            return View(await query.OrderByDescending(p => p.FechaRegistro).ToListAsync());
        }

        // ─────────────────────────────────────────────────────────────
        // GET: /Productos/Create
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Create()
        {
            await CargarProveedores();
            return View();
        }

        // ─────────────────────────────────────────────────────────────
        // POST: /Productos/Create
        // Criterio: no guardar si el IMEI ya existe → mostrar error
        // Criterio: mensaje de confirmación al guardar
        // ─────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Producto producto)
        {
            // Validación de negocio: IMEI único
            bool imeiDuplicado = await _context.Productos
                .AnyAsync(p => p.IMEI == producto.IMEI);

            if (imeiDuplicado)
            {
                ModelState.AddModelError("IMEI",
                    "Ya existe un producto registrado con este número IMEI. El IMEI debe ser único.");
            }

            if (!ModelState.IsValid)
            {
                await CargarProveedores(producto.ProveedorId);
                return View(producto);
            }

            producto.FechaRegistro = DateTime.Now;
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            // Mensaje de confirmación (criterio de aceptación)
            TempData["Exito"] = $"Producto '{producto.Modelo}' con IMEI {producto.IMEI} registrado exitosamente en el inventario.";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────
        // GET: /Productos/Edit/5
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Edit(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();

            await CargarProveedores(producto.ProveedorId);
            return View(producto);
        }

        // ─────────────────────────────────────────────────────────────
        // POST: /Productos/Edit/5
        // ─────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Producto producto)
        {
            if (id != producto.Id) return NotFound();

            // Validar IMEI único excluyendo el propio producto
            bool imeiDuplicado = await _context.Productos
                .AnyAsync(p => p.IMEI == producto.IMEI && p.Id != id);

            if (imeiDuplicado)
                ModelState.AddModelError("IMEI", "Otro producto ya tiene este IMEI registrado.");

            if (!ModelState.IsValid)
            {
                await CargarProveedores(producto.ProveedorId);
                return View(producto);
            }

            try
            {
                _context.Update(producto);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Producto '{producto.Modelo}' actualizado correctamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Productos.AnyAsync(p => p.Id == id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────
        // GET: /Productos/Details/5
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Details(int id)
        {
            var producto = await _context.Productos
                .Include(p => p.Proveedor)
                .Include(p => p.Movimientos.OrderByDescending(m => m.Fecha).Take(10))
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto == null) return NotFound();
            return View(producto);
        }

        // ─────────────────────────────────────────────────────────────
        // POST: /Productos/RegistrarMovimiento
        // Historia 2: actualizar stock tras venta/entrada de mercancía
        // ─────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarMovimiento(int productoId, string tipo, int cantidad, string? motivo)
        {
            var producto = await _context.Productos.FindAsync(productoId);
            if (producto == null) return NotFound();

            if (tipo == "SALIDA" && producto.Stock < cantidad)
            {
                TempData["Error"] = $"Stock insuficiente. Stock actual: {producto.Stock}.";
                return RedirectToAction(nameof(Details), new { id = productoId });
            }

            // Actualizar stock
            producto.Stock += tipo == "ENTRADA" ? cantidad : -cantidad;

            // Registrar movimiento para trazabilidad
            var movimiento = new MovimientoStock
            {
                ProductoId = productoId,
                Tipo       = tipo,
                Cantidad   = cantidad,
                Motivo     = motivo,
                Fecha      = DateTime.Now
            };

            _context.MovimientosStock.Add(movimiento);
            await _context.SaveChangesAsync();

            TempData["Exito"] = $"{tipo} de {cantidad} unidad(es) registrada. Nuevo stock: {producto.Stock}.";
            return RedirectToAction(nameof(Details), new { id = productoId });
        }

        // ─────────────────────────────────────────────────────────────
        // GET: /Productos/Delete/5
        // ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _context.Productos
                .Include(p => p.Proveedor)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto == null) return NotFound();
            return View(producto);
        }

        // POST: /Productos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
                TempData["Exito"] = "Producto eliminado del inventario.";
            }
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────
        // Helpers privados
        // ─────────────────────────────────────────────────────────────
        private async Task CargarProveedores(int? seleccionado = null)
        {
            var proveedores = await _context.Proveedores
                .Where(p => p.Activo)
                .OrderBy(p => p.RazonSocial)
                .ToListAsync();

            ViewBag.ProveedorId = new SelectList(proveedores, "Id", "RazonSocial", seleccionado);
        }
    }
}
