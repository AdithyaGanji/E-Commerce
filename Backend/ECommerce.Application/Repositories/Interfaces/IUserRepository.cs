using ECommerce.Domain.Models;

namespace ECommerce.Application.Repositories.Interfaces {
    public interface IUserRepository {
        Task<User?> GetUserByIdAsync(int id);
        Task<User?> GetUserByEmailAsync(string email);
        Task RegisterUserAsync(User user);
        Task DeleteUserAsync(User user);
    }
}
