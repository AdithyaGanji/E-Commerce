namespace ECommerce.ProductService.Exceptions {
    public class CategoryNotFoundException : Exception {
        public CategoryNotFoundException(string message) : base(message) { }
    }
}
