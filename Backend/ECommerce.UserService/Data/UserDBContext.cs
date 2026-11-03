using ECommerce.UserService.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.UserService.Data {
    public class UserDBContext(DbContextOptions<UserDBContext> options) : DbContext(options) {
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            modelBuilder.Entity<User>()
            .Property(u => u.Role)
            .HasConversion<string>();
        }
    }
}
