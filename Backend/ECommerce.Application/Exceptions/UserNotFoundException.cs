using System;

namespace ECommerce.Application.Exceptions {
    public class UserNotFoundException : Exception {
        public UserNotFoundException(string message) : base(message) { }
    }
}
