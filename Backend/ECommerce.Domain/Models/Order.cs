using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ECommerce.Domain.Models {
    public class Order {
        public int Id { get; set; }

        [ForeignKey("User")]
        public required int UserId { get; set; }
        public User? User { get; set; }

        public required DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        [Required]
        [MaxLength(255)]
        public required string ShippingAddress { get; set; }

        [ForeignKey("PaymentMethod")]
        public int PaymentMethodId { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }

        [ForeignKey("OrderStatus")]
        public required int OrderStatusId { get; set; }
        public OrderStatus? OrderStatus { get; set; }
    }
}
