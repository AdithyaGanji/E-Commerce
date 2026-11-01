using ECommerce.Domain.Models;

namespace ECommerce.Application.Repositories.Interfaces {
    public interface IRefreshTokenRepository {
        Task<RefreshToken?> GetRefreshTokenByHashAsync(string tokenHash);
        Task AddRefreshTokenAsync(RefreshToken refreshToken);
    }
}
