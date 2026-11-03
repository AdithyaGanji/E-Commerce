using System.ComponentModel.DataAnnotations;

namespace ECommerce.OrderService.Models {
    public class Order {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        [Required]
        [MaxLength(255)]
        public required string ShippingAddress { get; set; }

        public int PaymentMethodId { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }
        public int OrderStatusId { get; set; }
        public OrderStatus? OrderStatus { get; set; }
    }
}
