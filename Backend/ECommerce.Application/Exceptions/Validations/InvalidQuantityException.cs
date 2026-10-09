using System;

namespace ECommerce.Application.Exceptions.Validations {
    public class InvalidQuantityException : Exception {
        public InvalidQuantityException(string message) : base(message) { }
    }
}
