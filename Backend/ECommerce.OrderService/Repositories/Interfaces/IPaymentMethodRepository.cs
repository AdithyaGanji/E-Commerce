namespace ECommerce.OrderService.Repositories.Interfaces {
    public interface IPaymentMethodRepository {
        Task<bool> DoesPaymentMethodExistAsync(int paymentMethodId);
    }
}
