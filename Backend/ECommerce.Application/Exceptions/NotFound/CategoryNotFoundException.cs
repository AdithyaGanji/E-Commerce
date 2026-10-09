using System;

namespace ECommerce.Application.Exceptions.NotFound {
    public class CategoryNotFoundException : Exception {
        public CategoryNotFoundException(string message) : base(message) { }
    }
}
