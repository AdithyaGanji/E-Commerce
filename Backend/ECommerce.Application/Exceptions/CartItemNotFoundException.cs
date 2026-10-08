using System;

namespace ECommerce.Application.Exceptions
{
    public class CartItemNotFoundException : Exception
    {
        public CartItemNotFoundException(string message) : base(message) { }
    }
}
