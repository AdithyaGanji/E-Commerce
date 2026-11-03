using System;

namespace ECommerce.OrderService.Exceptions.NotFound {
    public class ProductNotFoundException : Exception {
        public ProductNotFoundException(string message) : base(message) { }
    }
}
