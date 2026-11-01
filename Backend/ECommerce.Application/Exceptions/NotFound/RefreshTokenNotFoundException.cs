namespace ECommerce.Application.Exceptions.NotFound {
    public class RefreshTokenNotFoundException : Exception {
        public RefreshTokenNotFoundException(string message) : base(message) { }
    }
}
