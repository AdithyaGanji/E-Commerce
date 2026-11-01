using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ECommerce.Application.DTOs.OrderItem {
    public class OrderItemDTO {
        public int Id { get; set; }
        public required int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ImageURL { get; set; }
        public required int OrderQuantity { get; set; }
        public required decimal UnitPrice { get; set; }
        public decimal ItemTotal => OrderQuantity * UnitPrice;
    }
}
