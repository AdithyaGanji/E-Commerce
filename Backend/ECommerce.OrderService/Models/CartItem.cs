using ECommerce.OrderService.DTOs.Product;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.OrderService.Models {
    public class CartItem {
        public int Id { get; set; }
        public int CartId { get; set; }
        public Cart? Cart { get; set; }
        public int ProductId { get; set; }

        [NotMapped]
        public ProductDTO? Product { get; set; }
        public int Quantity { get; set; }
    }
}
