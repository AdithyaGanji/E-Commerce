using System;

namespace ECommerce.Application.Exceptions.Validations {
    public class EmptyCartException : Exception {
        public EmptyCartException(string message) : base(message) { }
    }
}
