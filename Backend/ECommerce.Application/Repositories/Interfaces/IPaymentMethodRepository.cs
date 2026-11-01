namespace ECommerce.Application.Repositories.Interfaces {
    public interface IPaymentMethodRepository {
        Task<bool> DoesPaymentMethodExistAsync(int paymentMethodId);
    }
}
