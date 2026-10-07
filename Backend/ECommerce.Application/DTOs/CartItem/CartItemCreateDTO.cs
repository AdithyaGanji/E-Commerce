using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ECommerce.Application.DTOs.CartItem {
    public class CartItemCreateDTO {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
