using ECommerce.OrderService.Models;

namespace ECommerce.OrderService.Repositories.Interfaces {
    public interface IOrderRepository {
        Task AddOrderAsync(Order order);
        Task<Order?> GetOrderByIdAsync(int orderId);
        Task<List<Order>> GetAllOrdersAsync(int userId);
        Task<OrderItem?> GetOrderItemByIdAsync(int orderItemId);
        Task AddOrderItemAsync(OrderItem orderItem);
        Task SaveOrderAsync(Order order);
        Task<bool> DoesOrderStatusExistAsync(int statusId);
        Task UpdateOrderStatusAsync(int orderId, int newStatusId);
    }
}
