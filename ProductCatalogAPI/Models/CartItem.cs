namespace ProductCatalogAPI.Models
{
    /// <summary>
    /// Representa un item en el carrito de compras
    /// </summary>
    public class CartItem
    {
        /// <summary>
        /// Producto asociado al item
        /// </summary>
        public Product Product { get; set; } = null!;

        /// <summary>
        /// Cantidad de unidades del producto
        /// </summary>
        public int Cantidad { get; set; }

        public override string ToString()
        {
            return $"CartItem{{Product={Product}, Cantidad={Cantidad}}}";
        }
    }
}
