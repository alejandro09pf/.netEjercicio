using System.ComponentModel.DataAnnotations;

namespace ProductCatalogAPI.Models
{
    /// <summary>
    /// DTO para agregar un producto al carrito
    /// </summary>
    public class AddToCartRequest
    {
        /// <summary>
        /// ID del producto a agregar
        /// </summary>
        [Required(ErrorMessage = "El ID del producto es requerido")]
        [Range(1, long.MaxValue, ErrorMessage = "El ID debe ser mayor a 0")]
        public long ProductId { get; set; }

        /// <summary>
        /// Nombre del producto
        /// </summary>
        [Required(ErrorMessage = "El nombre es requerido")]
        [MinLength(1, ErrorMessage = "El nombre no puede estar vacío")]
        public string Nombre { get; set; } = string.Empty;
    }
}
