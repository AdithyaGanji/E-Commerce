using ECommerce.Application.DTOs.Products;
using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ECommerce.Application.DTOs.CartItem {
    public class CartItemDTO {
        public int Id { get; set; }
        public ProductDTO Product { get; set; }
        public int Quantity { get; set; }
        public decimal ItemTotal => Product.Price * Quantity;
    }
}
