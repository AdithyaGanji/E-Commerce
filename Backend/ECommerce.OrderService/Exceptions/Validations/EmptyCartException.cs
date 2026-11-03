using System;

namespace ECommerce.OrderService.Exceptions.Validations {
    public class EmptyCartException : Exception {
        public EmptyCartException(string message) : base(message) { }
    }
}
