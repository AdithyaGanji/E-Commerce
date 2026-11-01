using ECommerce.Application.Data;
using ECommerce.Application.Repositories.Interfaces;
using ECommerce.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Repositories {
    public class OrderRepository : IOrderRepository {
        private readonly AppDBContext _db;

        public OrderRepository(AppDBContext db) {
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
                            .ThenInclude(oi => oi.Product)
                            .Include(o => o.OrderStatus)
                            .Include(o => o.PaymentMethod)
                            .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        public async Task<List<Order>> GetAllOrdersAsync(int userId) {
            return await _db.Orders
                            .Include(o => o.OrderItems)
                            .ThenInclude(oi => oi.Product)
                            .Include(o => o.OrderStatus)
                            .Include(o => o.PaymentMethod)
                            .Where(o => o.UserId == userId)
                            .ToListAsync();
        }

        // --- ORDER ITEM OPERATIONS ---
        public async Task<OrderItem?> GetOrderItemByIdAsync(int orderItemId) {
            return await _db.OrderItems
                            .Include(oi => oi.Product)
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
