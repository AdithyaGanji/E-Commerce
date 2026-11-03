using ECommerce.OrderService.Models;

namespace ECommerce.OrderService.Repositories.Interfaces {
    public interface ICartRepository {
        Task<Cart?> GetCartByCartIdAsync(int cartId);
        Task<Cart?> GetCartByUserIdAsync(int userId);
        Task<Cart> CreateCartAsync(int userId);
        Task ClearCartAsync(int cartId);
        Task<CartItem?> GetCartItemByIdAsync(int cartItemId);
        Task<CartItem?> GetCartItemByCartIdAndProductIdAsync(int cartId, int productId);
        Task<CartItem?> AddCartItemAsync(CartItem cartItem);
        Task UpdateCartItemAsync(CartItem cartItem);
        Task DeleteCartItemAsync(int cartItemId);
    }
}
