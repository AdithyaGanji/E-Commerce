using ECommerce.Application.Data;
using ECommerce.Application.DTOs.CartItem;
using ECommerce.Application.Repositories.Interfaces;
using ECommerce.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Repositories {
    public class CartRepository : ICartRepository {
        public readonly AppDBContext _db;

        public CartRepository(AppDBContext db) {
            _db = db;
        }

        // --- CART OPERATIONS ---

        public async Task<Cart?> GetCartByCartIdAsync(int cartId) {
            return await _db.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.Id == cartId);
        }

        public async Task<Cart?> GetCartByUserIdAsync(int userId) {
            return await _db.Carts
                            .Include(c => c.Items)
                            .ThenInclude(ci => ci.Product)
                            .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Cart> CreateCartAsync(int userId) {
            var cart = new Cart { UserId = userId };

            await _db.Carts.AddAsync(cart);
            await _db.SaveChangesAsync();

            return cart;
        }

        public async Task ClearCartAsync(int cartId) {
            var cart = await _db.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.Id == cartId);
            if (cart != null) {
                _db.CartItems.RemoveRange(cart.Items);
                await _db.SaveChangesAsync();
            }
        }

        // --- CART ITEM OPERATIONS ---
        public async Task<CartItem?> GetCartItemByIdAsync(int cartItemId) {
            return await _db.CartItems
                .Include(ci => ci.Product)
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId);
        }
        public async Task<CartItem?> GetCartItemByCartIdAndProductIdAsync(int cartId, int productId) {
            return await _db.CartItems
                .Include(ci => ci.Product)
                .FirstOrDefaultAsync(ci => ci.CartId == cartId && ci.ProductId == productId);
        }

        public async Task<CartItem?> AddCartItemAsync(CartItem cartItem) {
            await _db.CartItems.AddAsync(cartItem);
            await _db.SaveChangesAsync();

            var cartItemWithProduct = await _db.CartItems.Include(ci => ci.Product).FirstOrDefaultAsync(ci => ci.Id == cartItem.Id);
            return cartItemWithProduct;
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
