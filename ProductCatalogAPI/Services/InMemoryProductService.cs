using ProductCatalogAPI.Models;
using System.Collections.Concurrent;

namespace ProductCatalogAPI.Services
{
    /// <summary>
    /// Implementación en memoria del servicio de productos
    /// Utiliza un diccionario thread-safe para almacenar los productos
    /// </summary>
    public class InMemoryProductService : IProductService
    {
        private readonly ConcurrentDictionary<long, Product> _products = new();

        public InMemoryProductService()
        {
            // Datos de prueba iniciales
            SeedData();
        }

        private void SeedData()
        {
            var sampleProducts = new[]
            {
                new Product { Id = 1, Nombre = "Laptop Dell XPS 15" },
                new Product { Id = 2, Nombre = "Mouse Logitech MX Master" },
                new Product { Id = 3, Nombre = "Teclado Mecánico Corsair" },
                new Product { Id = 4, Nombre = "Monitor Samsung 27\"" },
                new Product { Id = 5, Nombre = "Webcam Logitech C920" }
            };

            foreach (var product in sampleProducts)
            {
                _products.TryAdd(product.Id, product);
            }
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _products.Values.OrderBy(p => p.Id);
        }

        public Product? GetProductById(long id)
        {
            _products.TryGetValue(id, out var product);
            return product;
        }

        public Product CreateProduct(Product product)
        {
            if (_products.ContainsKey(product.Id))
            {
                throw new InvalidOperationException($"Ya existe un producto con el ID {product.Id}");
            }

            _products.TryAdd(product.Id, product);
            return product;
        }

        public Product? UpdateProduct(long id, Product product)
        {
            if (!_products.ContainsKey(id))
            {
                return null;
            }

            product.Id = id; // Asegurar que el ID no cambie
            _products[id] = product;
            return product;
        }

        public bool DeleteProduct(long id)
        {
            return _products.TryRemove(id, out _);
        }
    }
}
