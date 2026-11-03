using ECommerce.OrderService.DTOs.Product;

namespace ECommerce.OrderService.DTOs {
    public class CartItemDTO {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public ProductDTO Product { get; set; }
        public int Quantity { get; set; }
        public decimal ItemTotal { get; set; }
    }
}
