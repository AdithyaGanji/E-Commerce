using ECommerce.OrderService.DTOs;
using ECommerce.OrderService.DTOs.Product;
using ECommerce.OrderService.Exceptions;
using ECommerce.OrderService.Exceptions.NotFound;
using ECommerce.OrderService.Exceptions.Validations;
using ECommerce.OrderService.Models;
using ECommerce.OrderService.Repositories.Classes;

namespace ECommerce.OrderService.Services {
    public class OrderService {
        private readonly OrderRepository _orderRepository;
        private readonly PaymentMethodRepository _paymentMethodRepository;
        private readonly CartService _cartService;
        private readonly ProductServiceClient _productServiceClient;
        private readonly UserServiceClient _userServiceClient;

        public OrderService(
            OrderRepository orderRepository,
            ProductServiceClient productServiceClient,
            CartService cartService,
            UserServiceClient userServiceClient,
            PaymentMethodRepository paymentMethodRepository
        ) {
            _orderRepository = orderRepository;
            _productServiceClient = productServiceClient;
            _cartService = cartService;
            _userServiceClient = userServiceClient;
            _paymentMethodRepository = paymentMethodRepository;
        }

        public async Task<List<Order>?> GetAllOrdersAsync(int userId) {
            var existingUser = await _userServiceClient.GetUserByIdAsync(userId);
            if (!existingUser) {
                throw new Exception($"User with ID {userId} not found.");
            }

            var orders = await _orderRepository.GetAllOrdersAsync(userId);
            foreach (var order in orders)
                await PopulateOrderItemsWithProducts(order);

            return orders;
        }

        public async Task<Order?> GetOrderByIdAsync(int orderId) {
            var existingOrder = await _orderRepository.GetOrderByIdAsync(orderId);
            if (existingOrder == null) {
                throw new OrderNotFoundException($"Order with ID {orderId} not found.");
            }

            await PopulateOrderItemsWithProducts(existingOrder);
            return existingOrder;
        }

        public async Task<Order?> CreateOrderAsync(int userId, OrderCreateDTO orderCreateDTO) {
            var existingUser = await _userServiceClient.GetUserByIdAsync(userId);
            if (!existingUser) {
                throw new UserNotFoundException($"User with ID {userId} not found.");
            }

            bool paymentMethodExists = await _paymentMethodRepository.DoesPaymentMethodExistAsync(orderCreateDTO.PaymentMethodId);
            if (!paymentMethodExists) {
                throw new InvalidPaymentMethodException("Payment method does not exist.");
            }

            var cart = await _cartService.GetCartByUserIdAsync(userId);
            if (cart == null || cart.Items.Count == 0) {
                throw new Exception("Cart is empty.");
            }

            foreach (var cartItem in cart.Items) {
                var currentProduct = await _productServiceClient.GetProductByIdAsync(cartItem.ProductId);

                if (cartItem.Quantity > currentProduct!.StockQuantity) {
                    throw new InsufficientStockException($"Insufficient stock for product {currentProduct.Name}");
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
                var currentProduct = await _productServiceClient.GetProductByIdAsync(cartItem.ProductId);

                OrderItem orderItem = new() {
                    ProductId = cartItem.ProductId,
                    OrderId = order.Id,
                    OrderQuantity = cartItem.Quantity,
                    UnitPrice = currentProduct!.Price
                };

                // Deduct the stock quantity of the product
                currentProduct.StockQuantity -= cartItem.Quantity;
                await _productServiceClient.UpdateProductAsync(
                    currentProduct.Id,
                    new ProductStockReduceDTO {
                        Quantity = cartItem.Quantity
                    }
                );

                order.OrderItems.Add(orderItem);
            }

            // Save the order to the database
            await _orderRepository.SaveOrderAsync(order);

            // Clear the cart
            await _cartService.ClearCartAsync(userId);

            var orderWithOrderStatus = await _orderRepository.GetOrderByIdAsync(order.Id);
            await PopulateOrderItemsWithProducts(orderWithOrderStatus!);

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
            await PopulateOrderItemsWithProducts(updatedOrder!);

            return updatedOrder;
        }

        // --- HELPERS ---
        private async Task PopulateOrderItemsWithProducts(Order order) {
            if (order == null || order.OrderItems == null)
                return;

            foreach (var orderItem in order.OrderItems) {
                var product = await _productServiceClient.GetProductByIdAsync(orderItem.ProductId);
                orderItem.Product = product;
            }
        }
    }
}
