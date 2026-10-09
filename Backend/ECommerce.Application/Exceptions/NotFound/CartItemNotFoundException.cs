using System;

namespace ECommerce.Application.Exceptions.NotFound {
    public class CartItemNotFoundException : Exception {
        public CartItemNotFoundException(string message) : base(message) { }
    }
}
