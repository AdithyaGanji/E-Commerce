using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ECommerce.Domain.Models {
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

        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public Cart? Cart { get; set; } = new Cart();
    }
    public enum Role {
        Customer,
        Admin
    }
}
