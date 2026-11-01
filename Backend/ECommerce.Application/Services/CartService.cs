using ECommerce.Application.DTOs.CartItem;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Exceptions.NotFound;
using ECommerce.Application.Exceptions.Validations;
using ECommerce.Application.Repositories;
using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Services {
    public class CartService {
        private readonly CartRepository _repository;
        private readonly ProductService _productService;
        private readonly UserService _userService;

        public CartService(CartRepository repository, ProductService productService, UserService userService) {
            _repository = repository;
            _productService = productService;
            _userService = userService;
        }

        // --- CART OPERATIONS ---
        public async Task<Cart?> GetCartByUserIdAsync(int userId) {
            return await _repository.GetCartByUserIdAsync(userId);
        }

        public async Task<Cart> CreateCartAsync(int userId) {
            return await _repository.CreateCartAsync(userId);
        }

        public async Task ClearCartAsync(int userId) {
            var cart = await _repository.GetCartByUserIdAsync(userId);
            if (cart != null) {
                await _repository.ClearCartAsync(cart.Id);
            }
        }

        // --- CART ITEM OPERATIONS ---
        public async Task<CartItem?> AddCartItemAsync(int userId, CartItemCreateDTO cartItemCreateDTO) {
            var existingUser = await _userService.GetUserByIdAsync(userId);
            if (existingUser == null) {
                throw new UserNotFoundException($"User with ID {userId} not found.");
            }

            var existingProduct = await _productService.GetProductByIdAsync(cartItemCreateDTO.ProductId);
            if (existingProduct == null) {
                throw new ProductNotFoundException("Product not found.");
            }

            if (cartItemCreateDTO.Quantity > existingProduct.StockQuantity) {
                throw new InsufficientStockException("Quantity exceeds available stock.");
            }

            var cart = await _repository.GetCartByUserIdAsync(userId);
            if (cart == null) {
                cart = await _repository.CreateCartAsync(userId);
            }

            var existingCartItem = await _repository.GetCartItemByCartIdAndProductIdAsync(
                cart.Id, existingProduct.Id
            );
            if (existingCartItem != null) {
                existingCartItem.Quantity += cartItemCreateDTO.Quantity;
                await _repository.UpdateCartItemAsync(existingCartItem);

                return existingCartItem;
            }

            CartItem cartItem = new() {
                CartId = cart.Id,
                ProductId = cartItemCreateDTO.ProductId,
                Quantity = cartItemCreateDTO.Quantity
            };

            return await _repository.AddCartItemAsync(cartItem);
        }
        
        public async Task<Cart?> UpdateCartItemAsync(int userId, int cartItemId, CartItemUpdateDTO cartItemUpdateDTO) {
            await ValidateCartAndCartItem(userId, cartItemId);

            var cartItem = await _repository.GetCartItemByIdAsync(cartItemId);
            if (cartItem == null) {
                return null;
            }

            int oldQuantity = cartItem.Quantity;
            int newQuantity = cartItemUpdateDTO.Quantity;

            if (newQuantity - oldQuantity > cartItem.Product!.StockQuantity) {
                throw new InsufficientStockException("Quantity exceeds available stock.");
            }

            cartItem.Quantity = newQuantity;

            await _repository.UpdateCartItemAsync(cartItem);

            var cart = await _repository.GetCartByUserIdAsync(userId);
            return cart;
        }
        public async Task<Cart?> DeleteCartItemAsync(int userId, int cartItemId) {
            await ValidateCartAndCartItem(userId, cartItemId);

            var existingCartItem = await _repository.GetCartItemByIdAsync(cartItemId);
            if (existingCartItem == null) {
                return null;
            }

            await _repository.DeleteCartItemAsync(cartItemId);

            var cart = await _repository.GetCartByUserIdAsync(userId);
            return cart;
        }

        // --- HELPERS ---
        public async Task ValidateCartAndCartItem(int userId, int cartItemId) {
            var cart = await _repository.GetCartByUserIdAsync(userId);
            if (cart == null) {
                throw new CartNotFoundException("Cart not found.");
            }

            foreach (var item in cart.Items) {
                if (item.Id == cartItemId) {
                    return;
                }
            }

            throw new CartItemNotFoundException("Cart item not found in the user's cart.");
        }
    }
}
