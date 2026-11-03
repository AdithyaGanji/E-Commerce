using ECommerce.OrderService.Data;
using ECommerce.OrderService.Models;
using ECommerce.OrderService.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.OrderService.Repositories.Classes {
    public class OrderRepository : IOrderRepository {
        private readonly OrderDBContext _db;

        public OrderRepository(OrderDBContext db) {
            _db = db;
        }

        // --- ORDER OPERATIONS ---
        public async Task AddOrderAsync(Order order) {
            await _db.Orders.AddAsync(order);
            await _db.SaveChangesAsync();
        }

        public async Task<Order?> GetOrderByIdAsync(int orderId) {
            return await _db.Orders
                            .Include(o => o.OrderItems)
                            .Include(o => o.OrderStatus)
                            .Include(o => o.PaymentMethod)
                            .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        public async Task<List<Order>> GetAllOrdersAsync(int userId) {
            return await _db.Orders
                            .Include(o => o.OrderItems)
                            .Include(o => o.OrderStatus)
                            .Include(o => o.PaymentMethod)
                            .Where(o => o.UserId == userId)
                            .ToListAsync();
        }

        // --- ORDER ITEM OPERATIONS ---
        public async Task<OrderItem?> GetOrderItemByIdAsync(int orderItemId) {
            return await _db.OrderItems
                            .FirstOrDefaultAsync(oi => oi.Id == orderItemId);
        }

        public async Task AddOrderItemAsync(OrderItem orderItem) {
            await _db.OrderItems.AddAsync(orderItem);
            await _db.SaveChangesAsync();
        }

        public async Task SaveOrderAsync(Order order) {
            _db.Orders.Update(order);
            await _db.SaveChangesAsync();
        }

        // --- ORDER STATUS OPERATIONS ---
        public async Task<bool> DoesOrderStatusExistAsync(int statusId) {
            return await _db.OrderStatuses.AnyAsync(s => s.Id == statusId);
        }
        public async Task UpdateOrderStatusAsync(int orderId, int newStatusId) {
            var order = await _db.Orders.FindAsync(orderId);
            if (order != null) {
                order.OrderStatusId = newStatusId;

                _db.Orders.Update(order);
                await _db.SaveChangesAsync();
            }
        }
    }
}
