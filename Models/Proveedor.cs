using System.ComponentModel.DataAnnotations;

namespace ERP_UMB.Models
{
    /// <summary>
    /// Historia: Registro y gestión de proveedores
    /// Criterios de aceptación:
    ///   - Registrar razón social, NIT, contacto, teléfono y correo
    ///   - Permitir activar o desactivar proveedores
    ///   - Mostrar listado con opción de búsqueda
    /// </summary>
    public class Proveedor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La razón social es obligatoria.")]
        [StringLength(200, ErrorMessage = "La razón social no puede superar 200 caracteres.")]
        [Display(Name = "Razón Social")]
        public string RazonSocial { get; set; } = string.Empty;

        [Required(ErrorMessage = "El NIT es obligatorio.")]
        [StringLength(20, ErrorMessage = "El NIT no puede superar 20 caracteres.")]
        [Display(Name = "NIT")]
        public string NIT { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Nombre de Contacto")]
        public string? Contacto { get; set; }

        [StringLength(20)]
        [Phone(ErrorMessage = "Número de teléfono inválido.")]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Correo electrónico inválido.")]
        [Display(Name = "Correo Electrónico")]
        public string? Correo { get; set; }

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        [Display(Name = "Fecha de Registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Navegación
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string EstadoTexto => Activo ? "Activo" : "Inactivo";

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string ClaseEstado => Activo ? "success" : "secondary";
    }
}
