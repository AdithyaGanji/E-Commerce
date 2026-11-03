namespace ECommerce.OrderService.DTOs {
    public class OrderCreateDTO {
        public required string ShippingAddress { get; set; }
        public required int PaymentMethodId { get; set; }
    }
}
