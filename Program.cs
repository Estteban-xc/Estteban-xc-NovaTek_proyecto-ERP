using Microsoft.EntityFrameworkCore;
using ERP_UMB.Data;

var builder = WebApplication.CreateBuilder(args);

// ── Servicios ──────────────────────────────────────────────────
builder.Services.AddControllersWithViews();

// Entity Framework Core con SQL Server Express
builder.Services.AddDbContext<ErpDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// ── Middleware ─────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Ruta por defecto → Dashboard
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ── Aplicar migraciones automáticamente al iniciar ─────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ErpDbContext>();
    db.Database.EnsureCreated(); // Crea las tablas si no existen
}

app.Run();
