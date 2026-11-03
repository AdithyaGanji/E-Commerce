using System;

namespace ECommerce.OrderService.Exceptions.Validations {
    public class InvalidOrderStatusException : Exception {
        public InvalidOrderStatusException(string message) : base(message) { }
    }
}
