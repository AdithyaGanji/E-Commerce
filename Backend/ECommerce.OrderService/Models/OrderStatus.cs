using System.ComponentModel.DataAnnotations;

namespace ECommerce.OrderService.Models {
    public class OrderStatus {
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }
    }
}
