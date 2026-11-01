using ECommerce.Application.Data;
using ECommerce.Application.Repositories.Interfaces;
using ECommerce.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace ECommerce.Application.Repositories {
    public class UserRepository : IUserRepository {
        public readonly AppDBContext _db;

        public UserRepository(AppDBContext db) {
            _db = db;
        }

        public async Task<User?> GetUserByIdAsync(int id) {
            return await _db.Users.FindAsync(id);
        }

        public async Task<User?> GetUserByEmailAsync(string email) {
            return await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task RegisterUserAsync(User user) {
            await _db.Users.AddAsync(user);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(User user) {
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
        }
    }
}
