using ECommerce.OrderService.DTOs;

namespace ECommerce.OrderService.DTOs {
    public class CartDTO {
        public int Id { get; set; }
        public ICollection<CartItemDTO> Items { get; set; } = new List<CartItemDTO>();
        public decimal TotalPrice => CalculateTotalPrice();
        private decimal CalculateTotalPrice() {
            return Items.Sum(item => item.ItemTotal);
        }
    }
}
