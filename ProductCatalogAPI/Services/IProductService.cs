using ProductCatalogAPI.Models;

namespace ProductCatalogAPI.Services
{
    /// <summary>
    /// Interfaz para el servicio de gestión de productos
    /// </summary>
    public interface IProductService
    {
        IEnumerable<Product> GetAllProducts();
        Product? GetProductById(long id);
        Product CreateProduct(Product product);
        Product? UpdateProduct(long id, Product product);
        bool DeleteProduct(long id);
    }
}
