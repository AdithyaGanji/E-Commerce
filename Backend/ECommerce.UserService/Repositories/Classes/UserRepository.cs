using ECommerce.UserService.Data;
using ECommerce.UserService.Models;
using ECommerce.UserService.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.UserService.Repositories.Classes {
    public class UserRepository : IUserRepository {
        private readonly UserDBContext _db;

        public UserRepository(UserDBContext db) {
            _db = db;
        }

        public async Task<User?> GetUserByIdAsync(int id) {
            return await _db.Users.FindAsync(id);
        }

        public async Task<User?> GetUserByEmailAsync(string email) {
            var normalizedEmail = email.ToLower();
            return await _db.Users.FirstOrDefaultAsync(
                user => user.Email.ToLower() == normalizedEmail
            );
        }

        public async Task RegisterUserAsync(User user) {
            await _db.Users.AddAsync(user);
            await _db.SaveChangesAsync();
        }
    }
}
