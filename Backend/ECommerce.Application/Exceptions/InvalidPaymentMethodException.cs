using System;

namespace ECommerce.Application.Exceptions {
    public class InvalidPaymentMethodException : Exception {
        public InvalidPaymentMethodException(string message) : base(message) { }
    }
}
