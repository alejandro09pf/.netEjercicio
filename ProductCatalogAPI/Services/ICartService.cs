using ProductCatalogAPI.Models;

namespace ProductCatalogAPI.Services
{
    /// <summary>
    /// Interfaz para el servicio de gestión del carrito
    /// </summary>
    public interface ICartService
    {
        IEnumerable<CartItem> GetCartItems();
        CartItem AddToCart(long productId, string nombre);
        CartItem? UpdateQuantity(long productId, int cantidad);
        CartItem? IncreaseQuantity(long productId);
        CartItem? DecreaseQuantity(long productId);
        bool RemoveFromCart(long productId);
        void ClearCart();
        int GetTotalProducts();
        bool IsCartEmpty();
    }
}
