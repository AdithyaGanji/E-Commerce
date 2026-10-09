using System;

namespace ECommerce.Application.Exceptions.NotFound {
    public class ProductNotFoundException : Exception {
        public ProductNotFoundException(string message) : base(message) { }
    }
}
