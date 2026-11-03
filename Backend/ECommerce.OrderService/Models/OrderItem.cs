using ECommerce.OrderService.DTOs.Product;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.OrderService.Models {
    public class OrderItem {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        public int ProductId { get; set; }

        [NotMapped]
        public ProductDTO? Product { get; set; }
        public int OrderQuantity { get; set; }

        [Required]
        public decimal UnitPrice { get; set; }
    }
}
