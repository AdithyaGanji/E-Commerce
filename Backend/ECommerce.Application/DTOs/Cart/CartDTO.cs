using ECommerce.Application.DTOs.CartItem;
using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ECommerce.Application.DTOs.Cart {
    public class CartDTO {
        public int Id { get; set; }
        public ICollection<CartItemDTO> Items { get; set; } = new List<CartItemDTO>();
        public decimal TotalPrice => CalculateTotalPrice();
        private decimal CalculateTotalPrice() {
            return Items.Sum(item => item.ItemTotal);
        }
    }
}
