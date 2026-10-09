using System;

namespace ECommerce.Application.Exceptions.NotFound {
    public class OrderNotFoundException : Exception {
        public OrderNotFoundException(string message) : base(message) { }
    }
}
