using ECommerce.UserService.Data;
using ECommerce.UserService.Models;
using ECommerce.UserService.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.UserService.Repositories.Classes {
    public class RefreshTokenRepository : IRefreshTokenRepository {
        private readonly UserDBContext _db;

        public RefreshTokenRepository(UserDBContext db) {
            _db = db;
        }

        public async Task<RefreshToken?> GetRefreshTokenByHashAsync(string tokenHash) {
            return await _db.RefreshTokens.FirstOrDefaultAsync(token => token.TokenHash == tokenHash);
        }

        public async Task AddRefreshTokenAsync(RefreshToken refreshToken) {
            await _db.RefreshTokens.AddAsync(refreshToken);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteRefreshTokenAsync(RefreshToken refreshToken) {
            _db.RefreshTokens.Remove(refreshToken);
            await _db.SaveChangesAsync();
        }
    }
}
