using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Domain.Models {
    public class OrderItem {
        public int Id { get; set; }

        [ForeignKey(nameof(Order))]
        public required int OrderId { get; set; }
        public Order? Order { get; set; }

        [ForeignKey(nameof(Product))]
        public required int ProductId { get; set; }
        public Product? Product { get; set; }

        public required int OrderQuantity { get; set; }

        [Required]
        public required decimal UnitPrice { get; set; }
    }
}
