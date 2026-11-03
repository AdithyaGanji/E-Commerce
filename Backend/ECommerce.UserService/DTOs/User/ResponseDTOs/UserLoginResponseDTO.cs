namespace ECommerce.UserService.DTOs.User.ResponseDTOs {
    public class UserLoginResponseDTO {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Role { get; set; }
        public required string JWT { get; set; }
        public required string RefreshToken { get; set; }
    }
}
