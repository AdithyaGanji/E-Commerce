namespace ECommerce.OrderService.DTOs {
    public class OrderItemDTO {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ImageURL { get; set; }
        public int OrderQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal ItemTotal => OrderQuantity * UnitPrice;
    }
}
