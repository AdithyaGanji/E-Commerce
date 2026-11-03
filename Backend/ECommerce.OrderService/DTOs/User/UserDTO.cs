namespace ECommerce.OrderService.DTOs.User {
    public class UserDTO {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public required string JWT { get; set; }
        public required string RefreshToken { get; set; }
    }
}
