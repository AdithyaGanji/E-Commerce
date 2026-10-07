using ECommerce.Application.DTOs.CartItem;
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
        public async Task<Cart?> GetCartByUserIdAsync(int userId) {
            return await _repository.GetCartByUserIdAsync(userId);
        }

        public async Task<Cart> CreateCartAsync(int userId) {
            return await _repository.CreateCartAsync(userId);
        }

        public async Task<CartItem?> AddCartItemAsync(int userId, CartItemCreateDTO cartItemCreateDTO) {
            var existingUser = await _userService.GetUserByIdAsync(userId);
            if (existingUser == null) {
                throw new Exception($"User with ID {userId} not found.");
            }

            var existingProduct = await _productService.GetProductByIdAsync(cartItemCreateDTO.ProductId);
            if (existingProduct == null) {
                throw new Exception("Product not found.");
            }

            var cart = await _repository.GetCartByUserIdAsync(userId);
            if (cart == null) {
                cart = await _repository.CreateCartAsync(userId);
            }

            CartItem cartItem = new() {
                CartId = cart.Id,
                ProductId = cartItemCreateDTO.ProductId,
                Quantity = cartItemCreateDTO.Quantity
            };

            return await _repository.AddCartItemAsync(cartItem);
        }
        
        public async Task<CartItem?> UpdateCartItemAsync(int cartItemId, CartItemUpdateDTO cartItemUpdateDTO) {
            if (cartItemUpdateDTO.Quantity <= 0) {
                throw new Exception("Quantity must be greater than zero.");
            }

            var cartItem = await _repository.GetCartItemByIdAsync(cartItemId);
            if (cartItem == null) {
                return null;
            }

            cartItem.Quantity = cartItemUpdateDTO.Quantity;

            await _repository.UpdateCartItemAsync(cartItem);
            return cartItem;
        }
        public async Task<bool> DeleteCartItemAsync(int cartItemId) {
            var existingCartItem = await _repository.GetCartItemByIdAsync(cartItemId);
            if (existingCartItem == null) {
                return false;
            }

            await _repository.DeleteCartItemAsync(cartItemId);
            return true;
        }
    }
}
