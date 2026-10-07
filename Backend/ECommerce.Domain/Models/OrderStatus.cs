using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ECommerce.Domain.Models {
    public class OrderStatus {
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }
    }
}
