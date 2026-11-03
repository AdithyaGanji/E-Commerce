using System;

namespace ECommerce.OrderService.Exceptions.Validations {
    public class InsufficientStockException : Exception {
        public InsufficientStockException(string message) : base(message) { }
    }
}
