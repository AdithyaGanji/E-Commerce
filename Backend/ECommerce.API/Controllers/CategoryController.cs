using AutoMapper;
using ECommerce.Application.DTOs.Categories;
using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Services;
using ECommerce.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers {
    [ApiController]
    [Route("api/categories")]
    public class CategoryController : ControllerBase {
        private readonly CategoryService _service;
        private readonly IMapper _mapper;

        public CategoryController(CategoryService service, IMapper mapper) {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetAllCategories() {
            try {
                var categories = await _service.GetAllCategoriesAsync();
                var categoryDTOs = _mapper.Map<IEnumerable<CategoryDTO>>(categories);

                return Ok(categoryDTOs);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while retrieving categories: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDTO>> GetCategoryById(int id) {
            try {
                if (id <= 0)
                    return BadRequest("Invalid category ID.");

                var category = await _service.GetCategoryByIdAsync(id);
                if (category == null) {
                    return NotFound($"Category with ID {id} was not found.");
                }

                var categoryDTO = _mapper.Map<CategoryDTO>(category);
                return Ok(categoryDTO);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while retrieving the category: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<CategoryDTO>> AddCategory([FromBody] CategoryCreateAndUpdateDTO categoryCreateDTO) {
            try {
                if (categoryCreateDTO == null || categoryCreateDTO.Name == null || categoryCreateDTO.Name == "") {
                    return BadRequest("Category data is required.");
                }

                var category = _mapper.Map<Category>(categoryCreateDTO);
                await _service.AddCategoryAsync(category);

                var categoryDTO = _mapper.Map<CategoryDTO>(category);
                return StatusCode(201, categoryDTO);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while adding the category: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CategoryDTO>> UpdateCategory(int id, [FromBody] CategoryCreateAndUpdateDTO categoryUpdateDTO) {
            try {
                if (id <= 0)
                    return BadRequest("Invalid category ID.");
                if (categoryUpdateDTO == null || categoryUpdateDTO.Name == null || categoryUpdateDTO.Name == "") {
                    return BadRequest("Category data is required.");
                }

                var category = await _service.GetCategoryByIdAsync(id);
                if (category == null) {
                    return NotFound($"Category with ID {id} was not found.");
                }

                _mapper.Map(categoryUpdateDTO, category);
                await _service.UpdateCategoryAsync(category);
                
                var categoryDTO = _mapper.Map<CategoryDTO>(category);
                return Ok(categoryDTO);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while updating the category: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCategory(int id) {
            try {
                if (id <= 0)
                    return BadRequest("Invalid category ID.");

                bool deleteResult = await _service.DeleteCategoryAsync(id);
                if (!deleteResult) {
                    return NotFound($"Category with ID {id} was not found.");
                }

                return Ok($"Category with ID {id} has been deleted.");
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while deleting the category: {ex.Message}");
            }
        }
    }
}
