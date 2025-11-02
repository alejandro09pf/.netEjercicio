using ProductCatalogAPI.Models;
using System.Collections.Concurrent;

namespace ProductCatalogAPI.Services
{
    /// <summary>
    /// Implementación en memoria del servicio de carrito
    /// Utiliza un diccionario thread-safe para almacenar los items del carrito
    /// </summary>
    public class InMemoryCartService : ICartService
    {
        private readonly ConcurrentDictionary<long, CartItem> _cartItems = new();

        public IEnumerable<CartItem> GetCartItems()
        {
            return _cartItems.Values.OrderBy(item => item.Product.Id);
        }

        public CartItem AddToCart(long productId, string nombre)
        {
            var product = new Product { Id = productId, Nombre = nombre.Trim() };

            if (_cartItems.TryGetValue(productId, out var existingItem))
            {
                // Si el producto ya existe, incrementar cantidad
                existingItem.Cantidad++;
                return existingItem;
            }

            // Crear nuevo item en el carrito
            var newItem = new CartItem
            {
                Product = product,
                Cantidad = 1
            };

            _cartItems.TryAdd(productId, newItem);
            return newItem;
        }

        public CartItem? UpdateQuantity(long productId, int cantidad)
        {
            if (!_cartItems.TryGetValue(productId, out var item))
            {
                return null;
            }

            if (cantidad < 1)
            {
                throw new ArgumentException("La cantidad debe ser al menos 1");
            }

            item.Cantidad = cantidad;
            return item;
        }

        public CartItem? IncreaseQuantity(long productId)
        {
            if (!_cartItems.TryGetValue(productId, out var item))
            {
                return null;
            }

            item.Cantidad++;
            return item;
        }

        public CartItem? DecreaseQuantity(long productId)
        {
            if (!_cartItems.TryGetValue(productId, out var item))
            {
                return null;
            }

            if (item.Cantidad > 1)
            {
                item.Cantidad--;
            }

            return item;
        }

        public bool RemoveFromCart(long productId)
        {
            return _cartItems.TryRemove(productId, out _);
        }

        public void ClearCart()
        {
            _cartItems.Clear();
        }

        public int GetTotalProducts()
        {
            return _cartItems.Values.Sum(item => item.Cantidad);
        }

        public bool IsCartEmpty()
        {
            return _cartItems.IsEmpty;
        }
    }
}
