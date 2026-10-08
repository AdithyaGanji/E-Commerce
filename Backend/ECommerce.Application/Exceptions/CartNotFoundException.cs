using System;

namespace ECommerce.Application.Exceptions
{
    public class CartNotFoundException : Exception
    {
        public CartNotFoundException(string message) : base(message) { }
    }
}
