using System;

namespace ECommerce.OrderService.Exceptions.NotFound {
    public class OrderNotFoundException : Exception {
        public OrderNotFoundException(string message) : base(message) { }
    }
}
