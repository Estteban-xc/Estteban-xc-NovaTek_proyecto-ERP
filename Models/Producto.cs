using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP_UMB.Models
{
    /// <summary>
    /// Historia: Registro de productos con IMEI
    /// Criterios de aceptación:
    ///   - El IMEI debe ser único en el sistema
    ///   - Incluye modelo, capacidad, color, precio y número de serie
    ///   - Al guardar queda registrado en el inventario
    /// </summary>
    public class Producto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El modelo es obligatorio.")]
        [StringLength(100, ErrorMessage = "El modelo no puede superar 100 caracteres.")]
        [Display(Name = "Modelo")]
        public string Modelo { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Capacidad")]
        public string? Capacidad { get; set; }

        [StringLength(50)]
        [Display(Name = "Color")]
        public string? Color { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 99999999, ErrorMessage = "El precio debe ser mayor a cero.")]
        [Display(Name = "Precio")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "El IMEI es obligatorio.")]
        [StringLength(20, MinimumLength = 15, ErrorMessage = "El IMEI debe tener entre 15 y 20 caracteres.")]
        [RegularExpression(@"^\d+$", ErrorMessage = "El IMEI solo debe contener dígitos.")]
        [Display(Name = "IMEI")]
        public string IMEI { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
        [Display(Name = "Stock")]
        public int Stock { get; set; } = 1;

        [Display(Name = "Proveedor")]
        public int? ProveedorId { get; set; }

        [Display(Name = "Fecha de Registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Navegación
        public Proveedor? Proveedor { get; set; }
        public ICollection<MovimientoStock> Movimientos { get; set; } = new List<MovimientoStock>();

        // Propiedad calculada para el estado del stock
        [NotMapped]
        public string EstadoStock => Stock == 0 ? "Agotado"
                                   : Stock <= 3 ? "Stock Bajo"
                                   : "Disponible";

        [NotMapped]
        public string ClaseEstado => Stock == 0 ? "danger"
                                   : Stock <= 3 ? "warning"
                                   : "success";
    }
}
