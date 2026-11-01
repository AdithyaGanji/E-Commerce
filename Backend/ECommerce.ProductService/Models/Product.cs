using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ECommerce.ProductService.Models {
    public class Product {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }

        [MaxLength(100)]
        public string? Description { get; set; }

        [Required]
        public required decimal Price { get; set; }

        public required int StockQuantity { get; set; }

        [ForeignKey(nameof(Category))]
        public required int CategoryId { get; set; }

        public Category? Category { get; set; }
        public string? ImageURL { get; set; }
    }
}
