using System;

namespace ECommerce.Application.Exceptions.Validations {
    public class InvalidPaymentMethodException : Exception {
        public InvalidPaymentMethodException(string message) : base(message) { }
    }
}
