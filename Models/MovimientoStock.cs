using System.ComponentModel.DataAnnotations;

namespace ERP_UMB.Models
{
    /// <summary>
    /// Historia: Visualizar stock en tiempo real
    /// Registra cada movimiento de entrada/salida para trazabilidad
    /// y permite calcular el stock actual en tiempo real
    /// </summary>
    public class MovimientoStock
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Producto")]
        public int ProductoId { get; set; }

        [Required(ErrorMessage = "El tipo de movimiento es obligatorio.")]
        [StringLength(10)]
        [Display(Name = "Tipo")]
        public string Tipo { get; set; } = string.Empty; // "ENTRADA" o "SALIDA"

        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }

        [StringLength(200)]
        [Display(Name = "Motivo")]
        public string? Motivo { get; set; }

        [Display(Name = "Fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        // Navegación
        public Producto? Producto { get; set; }
    }
}
