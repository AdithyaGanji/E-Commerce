using ECommerce.UserService.Models;

namespace ECommerce.UserService.Repositories.Interfaces {
    public interface IRefreshTokenRepository {
        Task<RefreshToken?> GetRefreshTokenByHashAsync(string tokenHash);
        Task AddRefreshTokenAsync(RefreshToken refreshToken);
        Task DeleteRefreshTokenAsync(RefreshToken refreshToken);
    }
}
