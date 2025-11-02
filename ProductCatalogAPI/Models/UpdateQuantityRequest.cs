using System.ComponentModel.DataAnnotations;

namespace ProductCatalogAPI.Models
{
    /// <summary>
    /// DTO para actualizar la cantidad de un producto en el carrito
    /// </summary>
    public class UpdateQuantityRequest
    {
        /// <summary>
        /// Nueva cantidad (debe ser al menos 1)
        /// </summary>
        [Required(ErrorMessage = "La cantidad es requerida")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1")]
        public int Cantidad { get; set; }
    }
}
