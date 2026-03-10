using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ERP_UMB.Data;

namespace ERP_UMB.Controllers
{
    public class HomeController : Controller
    {
        private readonly ErpDbContext _context;
        public HomeController(ErpDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalProductos   = await _context.Productos.CountAsync();
            ViewBag.TotalProveedores = await _context.Proveedores.CountAsync(p => p.Activo);
            ViewBag.StockTotal       = await _context.Productos.SumAsync(p => (int?)p.Stock) ?? 0;
            ViewBag.AgotadosCount    = await _context.Productos.CountAsync(p => p.Stock == 0);
            ViewBag.BajosCount       = await _context.Productos.CountAsync(p => p.Stock > 0 && p.Stock <= 3);
            return View();
        }
    }
}
