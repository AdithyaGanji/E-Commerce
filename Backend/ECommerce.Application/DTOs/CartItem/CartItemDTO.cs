using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ECommerce.Application.DTOs.CartItem {
    public class CartItemDTO {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public required int Quantity { get; set; }
    }
}
