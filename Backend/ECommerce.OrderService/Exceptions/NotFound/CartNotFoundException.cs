using System;

namespace ECommerce.OrderService.Exceptions.NotFound {
    public class CartNotFoundException : Exception {
        public CartNotFoundException(string message) : base(message) { }
    }
}
