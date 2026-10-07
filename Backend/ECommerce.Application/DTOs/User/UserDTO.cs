using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ECommerce.Application.DTOs.User {
    public class UserDTO {
        public required string Name { get; set; }
        public required string Email { get; set; }
    }
}
