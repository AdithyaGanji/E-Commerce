using System.ComponentModel.DataAnnotations;

namespace ECommerce.OrderService.Models {
    public class PaymentMethod {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Name { get; set; }
    }
}
