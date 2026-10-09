using ECommerce.Application.DTOs.Order;
using ECommerce.Application.DTOs.OrderItem;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Exceptions.NotFound;
using ECommerce.Application.Exceptions.Validations;
using ECommerce.Application.Repositories;
using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Services {
    public class OrderService {
        private readonly OrderRepository _orderRepository;
        private readonly UserRepository _userRepository;
        private readonly CartService _cartService;
        private readonly PaymentMethodRepository _paymentMethodRepository;

        public OrderService(OrderRepository orderRepository, UserRepository userRepository, CartService cartService, PaymentMethodRepository paymentMethodRepository) {
            _orderRepository = orderRepository;
            _userRepository = userRepository;
            _cartService = cartService;
            _paymentMethodRepository = paymentMethodRepository;
        }

        public async Task<List<Order>?> GetAllOrdersAsync(int userId) {
            var existingUser = await _userRepository.GetUserByIdAsync(userId);
            if (existingUser == null) {
                throw new UserNotFoundException($"User with ID {userId} not found.");
            }

            return await _orderRepository.GetAllOrdersAsync(userId);
        }

        public async Task<Order?> GetOrderByIdAsync(int orderId) {
            var existingOrder = await _orderRepository.GetOrderByIdAsync(orderId);
            if (existingOrder == null) {
                throw new OrderNotFoundException($"Order with ID {orderId} not found.");
            }

            return existingOrder;
        }

        public async Task<Order?> CreateOrderAsync(int userId, OrderCreateDTO orderCreateDTO) {
            var existingUser = await _userRepository.GetUserByIdAsync(userId);
            if (existingUser == null) {
                throw new UserNotFoundException($"User with ID {userId} not found.");
            }

            bool paymentMethodExists = await _paymentMethodRepository.DoesPaymentMethodExistAsync(orderCreateDTO.PaymentMethodId);
            if (!paymentMethodExists) {
                throw new InvalidPaymentMethodException("Payment method does not exist.");
            }

            var cart = await _cartService.GetCartByUserIdAsync(userId);
            if (cart == null || cart.Items.Count == 0) {
                throw new EmptyCartException("Cart is empty.");
            }

            foreach (var cartItem in cart.Items) {
                if (cartItem.Quantity > cartItem.Product!.StockQuantity) {
                    throw new InsufficientStockException($"Insufficient stock for product {cartItem.Product.Name}");
                }
            }

            Order order = new() {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                OrderStatusId = 1,
                ShippingAddress = orderCreateDTO.ShippingAddress,
                PaymentMethodId = orderCreateDTO.PaymentMethodId
            };

            // Add the order to the database first to generate an OrderId for the OrderItems
            await _orderRepository.AddOrderAsync(order);

            foreach (var cartItem in cart.Items) {
                OrderItem orderItem = new() {
                    ProductId = cartItem.ProductId,
                    OrderId = order.Id,
                    OrderQuantity = cartItem.Quantity,
                    UnitPrice = cartItem.Product!.Price
                };

                // Deduct the stock quantity of the product
                cartItem.Product.StockQuantity -= cartItem.Quantity;

                order.OrderItems.Add(orderItem);
            }

            // Save the order to the database
            await _orderRepository.SaveOrderAsync(order);

            // Clear the cart
            await _cartService.ClearCartAsync(userId);

            var orderWithOrderStatus = await _orderRepository.GetOrderByIdAsync(order.Id);
            return orderWithOrderStatus;
        }

        public async Task<Order?> UpdateOrderStatusAsync(int orderId, int newStatusId) {
            var existingOrder = await _orderRepository.GetOrderByIdAsync(orderId);
            if (existingOrder == null) {
                throw new OrderNotFoundException($"Order with ID {orderId} not found.");
            }

            if (!await _orderRepository.DoesOrderStatusExistAsync(newStatusId)) {
                throw new InvalidOrderStatusException($"Order status with ID {newStatusId} does not exist.");
            }

            await _orderRepository.UpdateOrderStatusAsync(orderId, newStatusId);

            var updatedOrder = await _orderRepository.GetOrderByIdAsync(orderId);
            return updatedOrder;
        }
    }
}
