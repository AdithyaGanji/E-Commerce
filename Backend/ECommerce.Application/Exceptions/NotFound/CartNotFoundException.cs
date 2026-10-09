using System;

namespace ECommerce.Application.Exceptions.NotFound {
    public class CartNotFoundException : Exception {
        public CartNotFoundException(string message) : base(message) { }
    }
}
