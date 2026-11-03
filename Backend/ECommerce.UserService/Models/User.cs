using System.ComponentModel.DataAnnotations;

namespace ECommerce.UserService.Models {
    public class User {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string PasswordHash { get; set; }

        public Role Role { get; set; } = Role.Customer;
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }

    public enum Role {
        Customer,
        Admin
    }
}
