using ECommerce.OrderService.Data;
using ECommerce.OrderService.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.OrderService.Repositories.Classes {
    public class PaymentMethodRepository : IPaymentMethodRepository {
        private readonly OrderDBContext _db;

        public PaymentMethodRepository(OrderDBContext db) {
            _db = db;
        }

        public async Task<bool> DoesPaymentMethodExistAsync(int paymentMethodId) {
            return await _db.PaymentMethods.AnyAsync(pm => pm.Id == paymentMethodId);
        }
    }
}
