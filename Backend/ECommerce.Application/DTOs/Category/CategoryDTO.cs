using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ECommerce.Application.DTOs.Categories {
    public class CategoryDTO {
        public required int Id { get; set; }
        public required string Name { get; set; }
    }
}
