using System;

namespace ECommerce.OrderService.Exceptions.Validations {
    public class InvalidPaymentMethodException : Exception {
        public InvalidPaymentMethodException(string message) : base(message) { }
    }
}
