using Microsoft.AspNetCore.Mvc;
using ProductCatalogAPI.Models;
using ProductCatalogAPI.Services;

namespace ProductCatalogAPI.Controllers
{
    /// <summary>
    /// Controlador para gestionar el carrito de compras
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly ILogger<CartController> _logger;

        public CartController(ICartService cartService, ILogger<CartController> logger)
        {
            _cartService = cartService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todos los items del carrito
        /// </summary>
        /// <returns>Lista de items en el carrito</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CartItem>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<CartItem>> GetCartItems()
        {
            var items = _cartService.GetCartItems();
            _logger.LogInformation("Se obtuvieron {Count} items del carrito", items.Count());
            return Ok(items);
        }

        /// <summary>
        /// Agrega un producto al carrito (o incrementa su cantidad si ya existe)
        /// </summary>
        /// <param name="request">Datos del producto a agregar</param>
        /// <returns>Item del carrito creado o actualizado</returns>
        [HttpPost]
        [ProducesResponseType(typeof(CartItem), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<CartItem> AddToCart([FromBody] AddToCartRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var item = _cartService.AddToCart(request.ProductId, request.Nombre);
            _logger.LogInformation("Producto agregado al carrito: {Item}", item);

            return Ok(new
            {
                item,
                message = item.Cantidad > 1
                    ? $"Cantidad incrementada. Ahora tienes {item.Cantidad} unidades"
                    : "Producto agregado al carrito"
            });
        }

        /// <summary>
        /// Actualiza la cantidad de un producto en el carrito
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <param name="request">Nueva cantidad</param>
        /// <returns>Item actualizado</returns>
        [HttpPut("{id}/quantity")]
        [ProducesResponseType(typeof(CartItem), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<CartItem> UpdateQuantity(long id, [FromBody] UpdateQuantityRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var item = _cartService.UpdateQuantity(id, request.Cantidad);

                if (item == null)
                {
                    _logger.LogWarning("Producto con ID {Id} no encontrado en el carrito", id);
                    return NotFound(new { message = $"Producto con ID {id} no encontrado en el carrito" });
                }

                _logger.LogInformation("Cantidad actualizada para producto {Id}: {Cantidad}", id, request.Cantidad);
                return Ok(item);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error al actualizar cantidad");
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Incrementa la cantidad de un producto en 1
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <returns>Item actualizado</returns>
        [HttpPost("{id}/increase")]
        [ProducesResponseType(typeof(CartItem), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<CartItem> IncreaseQuantity(long id)
        {
            var item = _cartService.IncreaseQuantity(id);

            if (item == null)
            {
                _logger.LogWarning("Producto con ID {Id} no encontrado en el carrito", id);
                return NotFound(new { message = $"Producto con ID {id} no encontrado en el carrito" });
            }

            _logger.LogInformation("Cantidad incrementada para producto {Id}: {Cantidad}", id, item.Cantidad);
            return Ok(item);
        }

        /// <summary>
        /// Decrementa la cantidad de un producto en 1 (mínimo 1)
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <returns>Item actualizado</returns>
        [HttpPost("{id}/decrease")]
        [ProducesResponseType(typeof(CartItem), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<CartItem> DecreaseQuantity(long id)
        {
            var item = _cartService.DecreaseQuantity(id);

            if (item == null)
            {
                _logger.LogWarning("Producto con ID {Id} no encontrado en el carrito", id);
                return NotFound(new { message = $"Producto con ID {id} no encontrado en el carrito" });
            }

            _logger.LogInformation("Cantidad decrementada para producto {Id}: {Cantidad}", id, item.Cantidad);
            return Ok(item);
        }

        /// <summary>
        /// Elimina un producto del carrito
        /// </summary>
        /// <param name="id">ID del producto a eliminar</param>
        /// <returns>Resultado de la operación</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult RemoveFromCart(long id)
        {
            var removed = _cartService.RemoveFromCart(id);

            if (!removed)
            {
                _logger.LogWarning("Producto con ID {Id} no encontrado en el carrito", id);
                return NotFound(new { message = $"Producto con ID {id} no encontrado en el carrito" });
            }

            _logger.LogInformation("Producto con ID {Id} eliminado del carrito", id);
            return NoContent();
        }

        /// <summary>
        /// Vacía completamente el carrito
        /// </summary>
        /// <returns>Resultado de la operación</returns>
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult ClearCart()
        {
            _cartService.ClearCart();
            _logger.LogInformation("Carrito vaciado");
            return NoContent();
        }

        /// <summary>
        /// Obtiene el total de productos en el carrito
        /// </summary>
        /// <returns>Número total de productos (suma de cantidades)</returns>
        [HttpGet("total")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public ActionResult GetTotal()
        {
            var total = _cartService.GetTotalProducts();
            var isEmpty = _cartService.IsCartEmpty();

            return Ok(new
            {
                total,
                isEmpty,
                itemCount = _cartService.GetCartItems().Count()
            });
        }
    }
}
