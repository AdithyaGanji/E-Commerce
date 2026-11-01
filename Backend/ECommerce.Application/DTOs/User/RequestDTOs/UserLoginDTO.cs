using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ECommerce.Application.DTOs.User.RequestDTOs {
    public class UserLoginDTO {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
