using System;

namespace ECommerce.Application.Exceptions.Validations {
    public class InsufficientStockException : Exception {
        public InsufficientStockException(string message) : base(message) { }
    }
}
