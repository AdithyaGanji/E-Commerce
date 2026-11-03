using ECommerce.OrderService.DTOs;
using ECommerce.OrderService.DTOs.Product;
using ECommerce.OrderService.Exceptions;
using ECommerce.OrderService.Exceptions.NotFound;
using ECommerce.OrderService.Exceptions.Validations;
using ECommerce.OrderService.Models;
using ECommerce.OrderService.Repositories.Classes;

namespace ECommerce.OrderService.Services {
    public class CartService {
        private readonly CartRepository _repository;
        private readonly UserServiceClient _userServiceClient;
        private readonly ProductServiceClient _productServiceClient;

        public CartService(
            CartRepository repository,
            ProductServiceClient productServiceClient,
            UserServiceClient userServiceClient
        ) {
            _repository = repository;
            _productServiceClient = productServiceClient;
            _userServiceClient = userServiceClient;
        }

        // --- CART OPERATIONS ---
        public async Task<Cart?> GetCartByUserIdAsync(int userId) {
            var cart = await _repository.GetCartByUserIdAsync(userId);
            await PopulateCartItemsWithProducts(cart!);

            return cart;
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
            var existingUser = await _userServiceClient.GetUserByIdAsync(userId);
            if (!existingUser) {
                throw new UserNotFoundException($"User with ID {userId} not found.");
            }

            var existingProduct = await _productServiceClient.GetProductByIdAsync(cartItemCreateDTO.ProductId);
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
                Quantity = cartItemCreateDTO.Quantity,
                ProductId = cartItemCreateDTO.ProductId,
                Product = existingProduct
            };

            await _repository.AddCartItemAsync(cartItem);
            return cartItem;
        }

        public async Task<Cart?> UpdateCartItemAsync(int userId, int cartItemId, CartItemUpdateDTO cartItemUpdateDTO) {
            await ValidateCartAndCartItem(userId, cartItemId);

            var cartItem = await _repository.GetCartItemByIdAsync(cartItemId);
            if (cartItem == null) {
                return null;
            }

            int oldQuantity = cartItem.Quantity;
            int newQuantity = cartItemUpdateDTO.Quantity;
               
            var existingProduct = await _productServiceClient.GetProductByIdAsync(cartItem.ProductId);
            if (newQuantity - oldQuantity > existingProduct!.StockQuantity) {
                throw new InsufficientStockException("Quantity exceeds available stock.");
            }

            cartItem.Quantity = newQuantity;

            await _repository.UpdateCartItemAsync(cartItem);

            var cart = await _repository.GetCartByUserIdAsync(userId);
            await PopulateCartItemsWithProducts(cart!);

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
            await PopulateCartItemsWithProducts(cart!);

            return cart;
        }

        // --- HELPERS ---
        private async Task ValidateCartAndCartItem(int userId, int cartItemId) {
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

        private async Task PopulateCartItemsWithProducts(Cart cart) {
            if (cart == null || cart.Items == null)
                return;

            foreach (var item in cart.Items) {
                var product = await _productServiceClient.GetProductByIdAsync(item.ProductId);
                item.Product = product;
            }
        }
    }
}
