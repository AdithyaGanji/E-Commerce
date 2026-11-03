namespace ECommerce.OrderService.Exceptions.NotFound {
    public class CartItemNotFoundException : Exception {
        public CartItemNotFoundException(string message) : base(message) { }
    }
}
