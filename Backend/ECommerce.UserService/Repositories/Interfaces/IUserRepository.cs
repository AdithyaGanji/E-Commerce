using ECommerce.UserService.Models;

namespace ECommerce.UserService.Repositories.Interfaces {
    public interface IUserRepository {
        Task<User?> GetUserByIdAsync(int id);
        Task<User?> GetUserByEmailAsync(string email);
        Task RegisterUserAsync(User user);
    }
}
