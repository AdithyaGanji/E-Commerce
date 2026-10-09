using System;

namespace ECommerce.Application.Exceptions.NotFound {
    public class UserNotFoundException : Exception {
        public UserNotFoundException(string message) : base(message) { }
    }
}
