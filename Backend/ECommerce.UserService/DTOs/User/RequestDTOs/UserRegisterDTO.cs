using System.ComponentModel.DataAnnotations;

namespace ECommerce.UserService.DTOs.User.RequestDTOs {
    public class UserRegisterDTO {
        public required string Name { get; set; }

        [EmailAddress]
        public required string Email { get; set; }

        public required string Password { get; set; }
    }
}
