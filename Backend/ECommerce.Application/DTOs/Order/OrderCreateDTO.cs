using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.DTOs.Order {
    public class OrderCreateDTO {
        public required string ShippingAddress { get; set; }
        public required int PaymentMethodId { get; set; }
    }
}
