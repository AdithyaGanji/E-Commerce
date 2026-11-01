using ECommerce.Application.Data;
using ECommerce.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Repositories {
    public class PaymentMethodRepository : IPaymentMethodRepository {
        private readonly AppDBContext _db;

        public PaymentMethodRepository(AppDBContext db) {
            _db = db;
        }

        public async Task<bool> DoesPaymentMethodExistAsync(int paymentMethodId) {
            return await _db.PaymentMethods.AnyAsync(pm => pm.Id == paymentMethodId);
        }
    }
}
