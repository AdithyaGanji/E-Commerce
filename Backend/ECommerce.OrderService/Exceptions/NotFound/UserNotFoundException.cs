using System;

namespace ECommerce.OrderService.Exceptions.NotFound {
    public class UserNotFoundException : Exception {
        public UserNotFoundException(string message) : base(message) { }
    }
}
