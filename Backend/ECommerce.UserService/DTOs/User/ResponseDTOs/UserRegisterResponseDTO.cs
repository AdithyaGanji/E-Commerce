namespace ECommerce.UserService.DTOs.User.ResponseDTOs {
    public class UserRegisterResponseDTO {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Role { get; set; }
    }
}
