using ECommerce.Application.DTOs.OrderItem;
using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ECommerce.Application.DTOs.Order {
    public class OrderDTO {
        public int Id { get; set; }
        public ICollection<OrderItemDTO> OrderItems { get; set; } = new List<OrderItemDTO>();
        public required DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public string OrderStatus { get; set; }
        public string ShippingAddress { get; set; }
        public string PaymentMethod { get; set; }
        public decimal OrderTotal => CalculateOrderTotal();
        private decimal CalculateOrderTotal() {
            return OrderItems.Sum(item => item.ItemTotal);
        }
    }
}
