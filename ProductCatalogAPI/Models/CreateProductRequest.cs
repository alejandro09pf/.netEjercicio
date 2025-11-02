using System.ComponentModel.DataAnnotations;

namespace ProductCatalogAPI.Models
{
    /// <summary>
    /// DTO para crear o actualizar un producto
    /// </summary>
    public class CreateProductRequest
    {
        /// <summary>
        /// ID del producto (debe ser mayor a 0)
        /// </summary>
        [Required(ErrorMessage = "El ID es requerido")]
        [Range(1, long.MaxValue, ErrorMessage = "El ID debe ser mayor a 0")]
        public long Id { get; set; }

        /// <summary>
        /// Nombre del producto (no puede estar vacío)
        /// </summary>
        [Required(ErrorMessage = "El nombre es requerido")]
        [MinLength(1, ErrorMessage = "El nombre no puede estar vacío")]
        public string Nombre { get; set; } = string.Empty;
    }
}
