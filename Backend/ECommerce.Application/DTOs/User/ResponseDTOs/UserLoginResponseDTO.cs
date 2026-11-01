using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ECommerce.Application.DTOs.User {
    public class UserLoginResponseDTO {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Role { get; set; }
        public required string JWT { get; set; }
        public required string RefreshToken { get; set; }
    }
}
