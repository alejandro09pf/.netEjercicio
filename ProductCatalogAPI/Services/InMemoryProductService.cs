using Microsoft.EntityFrameworkCore;
using ProductCatalogAPI.Data;
using ProductCatalogAPI.Models;

namespace ProductCatalogAPI.Services
{
    /// <summary>
    /// Implementación del servicio de productos usando Entity Framework Core con InMemoryDatabase
    /// </summary>
    public class InMemoryProductService : IProductService
    {
        private readonly ProductCatalogContext _context;

        public InMemoryProductService(ProductCatalogContext context)
        {
            _context = context;
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _context.Products.OrderBy(p => p.Id).ToList();
        }

        public Product? GetProductById(long id)
        {
            return _context.Products.Find(id);
        }

        public Product CreateProduct(Product product)
        {
            if (_context.Products.Any(p => p.Id == product.Id))
            {
                throw new InvalidOperationException($"Ya existe un producto con el ID {product.Id}");
            }

            _context.Products.Add(product);
            _context.SaveChanges();
            return product;
        }

        public Product? UpdateProduct(long id, Product product)
        {
            var existingProduct = _context.Products.Find(id);

            if (existingProduct == null)
            {
                return null;
            }

            existingProduct.Nombre = product.Nombre;
            _context.SaveChanges();
            return existingProduct;
        }

        public bool DeleteProduct(long id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
            {
                return false;
            }

            _context.Products.Remove(product);
            _context.SaveChanges();
            return true;
        }
    }
}
