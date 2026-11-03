using AutoMapper;
using ECommerce.ProductService.Exceptions;
using ECommerce.ProductService.Models;
using ECommerce.ProductService.DTOs.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using ProductServiceClass = ECommerce.ProductService.Services.ProductService;

namespace ECommerce.ProductService.Controllers {
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase {
        private readonly ProductServiceClass _service;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public ProductController(
            ProductServiceClass service,
            IMapper mapper,
            IConfiguration configuration
        ) {
            _service = service;
            _mapper = mapper;
            _configuration = configuration;
        }

        [HttpGet("homepage")]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetProductsForHomepage() {
            try {
                var products = await _service.GetProductsForHomepageAsync();
                var productDTOs = _mapper.Map<IEnumerable<ProductDTO>>(products);

                return Ok(productDTOs);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while retrieving products: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetAllProducts([FromQuery] string? category = null) {
            try {
                if (category != null && category.Length == 0)
                    return BadRequest("Category name cannot be an empty string.");

                var products = await _service.GetAllProductsAsync(category);
                var productDTOs = _mapper.Map<IEnumerable<ProductDTO>>(products);

                return Ok(productDTOs);
            } catch (CategoryNotFoundException ex) {
                return NotFound(ex.Message);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while retrieving products: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTO>> GetProductById(int id) {
            try {
                if (id <= 0)
                    return BadRequest("Invalid product ID.");

                var product = await _service.GetProductByIdAsync(id);
                if (product == null) {
                    return NotFound($"Product with ID {id} was not found.");
                }

                var productDTO = _mapper.Map<ProductDTO>(product);
                return Ok(productDTO);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while retrieving the product: {ex.Message}");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ProductDTO>> AddProduct([FromBody] ProductCreateDTO productCreateDTO) {
            try {
                if (productCreateDTO == null || string.IsNullOrWhiteSpace(productCreateDTO.Name)) {
                    return BadRequest("Product data is required.");
                }
                if (productCreateDTO.Price <= 0) {
                    return BadRequest("Product price must be greater than zero.");
                }

                var product = _mapper.Map<Product>(productCreateDTO);
                await _service.AddProductAsync(product);

                var productWithCategory = await _service.GetProductByIdAsync(product.Id);

                var productDTO = _mapper.Map<ProductDTO>(productWithCategory);
                return StatusCode(201, productDTO);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while adding the product: {ex.Message}");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductDTO>> UpdateProduct(int id, [FromBody] ProductUpdateDTO productUpdateDTO) {
            try {
                if (id <= 0)
                    return BadRequest("Invalid product ID.");
                if (productUpdateDTO == null || string.IsNullOrWhiteSpace(productUpdateDTO.Name)) {
                    return BadRequest("Product data is required.");
                }
                if (productUpdateDTO.Price <= 0) {
                    return BadRequest("Product price must be greater than zero.");
                }

                var product = await _service.GetProductByIdAsync(id);
                if (product == null) {
                    return NotFound($"Product with ID {id} was not found.");
                }

                _mapper.Map(productUpdateDTO, product);
                await _service.UpdateProductAsync(product);
                
                var productDTO = _mapper.Map<ProductDTO>(product);
                return Ok(productDTO);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while updating the product: {ex.Message}");
            }
        }

        [HttpPut("{id}/stock/reduce")]
        public async Task<ActionResult> ReduceProductStock(int id, [FromBody] ProductStockReduceDTO productDTO) {
            try {
                var apiKey = Request.Headers["API_KEY"]!.ToString();
                var expectedApiKey = _configuration["ServiceAuthentication:ApiKey"];

                if (apiKey != expectedApiKey) {
                    return Unauthorized("Missing or invalid Authorization header.");
                }

                if (id <= 0)
                    return BadRequest("Invalid product ID.");

                if (productDTO == null || productDTO.Quantity <= 0) {
                    return BadRequest("Stock quantity must be a positive integer.");
                }

                var existingProduct = await _service.GetProductByIdAsync(id);
                if (existingProduct == null) {
                    return NotFound($"Product with ID {id} was not found.");
                }

                if (productDTO.Quantity > existingProduct.StockQuantity) {
                    return BadRequest("Cannot reduce stock below zero.");
                }

                existingProduct.StockQuantity -= productDTO.Quantity;

                await _service.UpdateProductAsync(existingProduct);
                return NoContent();
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while reducing the stock: {ex.Message}");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduct(int id) {
            try {
                if (id <= 0)
                    return BadRequest("Invalid product ID.");

                bool deleteResult = await _service.DeleteProductAsync(id);
                if (!deleteResult) {
                    return NotFound($"Product with ID {id} was not found.");
                }

                return Ok($"Product with ID {id} has been deleted.");
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while deleting the product: {ex.Message}");
            }
        }
    }
}
