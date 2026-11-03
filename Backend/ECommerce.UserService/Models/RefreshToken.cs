using System.ComponentModel.DataAnnotations;

namespace ECommerce.UserService.Models {
    public class RefreshToken {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }

        [Required]
        public required string TokenHash { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime ExpiresAt { get; set; }
    }
}
