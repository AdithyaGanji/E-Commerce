using ECommerce.Application.DTOs.OrderItem;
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

        public OrderService(OrderRepository orderRepository, UserRepository userRepository, CartService cartService) {
            _orderRepository = orderRepository;
            _userRepository = userRepository;
            _cartService = cartService;
        }

        public async Task<List<Order>?> GetAllOrdersAsync(int userId) {
            var existingUser = await _userRepository.GetUserByIdAsync(userId);
            if (existingUser == null) {
                return null;
            }

            return await _orderRepository.GetAllOrdersAsync(userId);
        }

        public async Task<Order?> CreateOrderAsync(int userId) {
            var existingUser = await _userRepository.GetUserByIdAsync(userId);
            if (existingUser == null) {
                return null;
            }

            var cart = await _cartService.GetCartByUserIdAsync(userId);
            if (cart == null || cart.Items.Count == 0) {
                throw new InvalidOperationException("Cart is empty.");
            }

            Order order = new() {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                OrderStatusId = 1
            };

            await _orderRepository.AddOrderAsync(order);

            foreach (var cartItem in cart.Items) {
                OrderItem orderItem = new() {
                    ProductId = cartItem.ProductId,
                    OrderId = order.Id,
                    OrderQuantity = cartItem.Quantity,
                    UnitPrice = cartItem.Product!.Price
                };

                order.OrderItems.Add(orderItem);
            }

            await _orderRepository.SaveOrderAsync(order);

            var orderWithOrderStatus = await _orderRepository.GetOrderByIdAsync(order.Id);
            return orderWithOrderStatus;
        }
    }
}
