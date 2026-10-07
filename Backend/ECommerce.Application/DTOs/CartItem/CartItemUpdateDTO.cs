using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ECommerce.Application.DTOs.CartItem {
    public class CartItemUpdateDTO {
        public required int Quantity { get; set; }
    }
}
