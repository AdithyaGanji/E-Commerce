using ECommerce.OrderService.Data;
using ECommerce.OrderService.Models;
using ECommerce.OrderService.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.OrderService.Repositories.Classes {
    public class CartRepository : ICartRepository {
        private readonly OrderDBContext _db;

        public CartRepository(OrderDBContext db) {
            _db = db;
        }

        public async Task<Cart?> GetCartByCartIdAsync(int cartId) {
            return await _db.Carts
                .Include(cart => cart.Items)
                .FirstOrDefaultAsync(cart => cart.Id == cartId);
        }

        public async Task<Cart?> GetCartByUserIdAsync(int userId) {
            return await _db.Carts
                .Include(cart => cart.Items)
                .FirstOrDefaultAsync(cart => cart.UserId == userId);
        }

        public async Task<Cart> CreateCartAsync(int userId) {
            var cart = new Cart { UserId = userId };
            await _db.Carts.AddAsync(cart);
            await _db.SaveChangesAsync();
            return cart;
        }

        public async Task ClearCartAsync(int cartId) {
            var cart = await _db.Carts
                .Include(cart => cart.Items)
                .FirstOrDefaultAsync(cart => cart.Id == cartId);

            if (cart != null) {
                _db.CartItems.RemoveRange(cart.Items);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<CartItem?> GetCartItemByIdAsync(int cartItemId) {
            return await _db.CartItems.FirstOrDefaultAsync(item => item.Id == cartItemId);
        }

        public async Task<CartItem?> GetCartItemByCartIdAndProductIdAsync(int cartId, int productId) {
            return await _db.CartItems.FirstOrDefaultAsync(
                item => item.CartId == cartId && item.ProductId == productId
            );
        }

        public async Task<CartItem?> AddCartItemAsync(CartItem cartItem) {
            await _db.CartItems.AddAsync(cartItem);
            await _db.SaveChangesAsync();
            return cartItem;
        }

        public async Task UpdateCartItemAsync(CartItem cartItem) {
            _db.CartItems.Update(cartItem);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteCartItemAsync(int cartItemId) {
            var cartItem = await _db.CartItems.FindAsync(cartItemId);
            if (cartItem != null) {
                _db.CartItems.Remove(cartItem);
                await _db.SaveChangesAsync();
            }
        }
    }
}
