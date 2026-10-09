using System;

namespace ECommerce.Application.Exceptions.Validations {
    public class InvalidOrderStatusException : Exception {
        public InvalidOrderStatusException(string message) : base(message) { }
    }
}
