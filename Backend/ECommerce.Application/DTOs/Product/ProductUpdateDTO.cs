using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.DTOs.Products {
    public class ProductUpdateDTO {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required decimal Price { get; set; }
        public required int StockQuantity { get; set; }
        public required int CategoryId { get; set; }
        public string? ImageURL { get; set; }
    }
}
