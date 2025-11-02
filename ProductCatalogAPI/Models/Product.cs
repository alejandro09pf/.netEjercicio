namespace ProductCatalogAPI.Models
{
    /// <summary>
    /// Representa un producto en el catálogo
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Identificador único del producto
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Nombre del producto
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"Product{{Id={Id}, Nombre='{Nombre}'}}";
        }
    }
}
