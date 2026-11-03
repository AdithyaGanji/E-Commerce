using ECommerce.OrderService.DTOs;

namespace ECommerce.OrderService.DTOs {
    public class OrderDTO {
        public int Id { get; set; }
        public ICollection<OrderItemDTO> OrderItems { get; set; } = new List<OrderItemDTO>();
        public DateTime OrderDate { get; set; }
        public required string OrderStatus { get; set; }
        public required string ShippingAddress { get; set; }
        public required string PaymentMethod { get; set; }
        public decimal OrderTotal => OrderItems.Sum(item => item.ItemTotal);
    }
}
