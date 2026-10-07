using AutoMapper;
using ECommerce.Application.DTOs.Cart;
using ECommerce.Application.DTOs.CartItem;
using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Services;
using ECommerce.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers {
    [ApiController]
    [Route("api/carts")]
    public class CartController : ControllerBase {
        private readonly CartService _service;
        private readonly IMapper _mapper;

        public CartController(CartService service, IMapper mapper) {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<CartDTO>> GetCartByUserId(int userId) {
            try {
                if (userId <= 0)
                    return BadRequest("Invalid user ID.");

                var cart = await _service.GetCartByUserIdAsync(userId);
                if (cart == null) {
                    return NotFound($"Cart for user ID {userId} was not found.");
                }

                var cartDTO = _mapper.Map<CartDTO>(cart);
                return Ok(cartDTO);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while retrieving the cart: {ex.Message}");
            }
        }

        [HttpPost("{userId}")]
        public async Task<ActionResult<CartItemDTO>> AddCartItem([FromRoute] int userId, [FromBody] CartItemCreateDTO cartItemCreateDTO) {
            try {
                if (userId <= 0)
                    return BadRequest("Invalid user ID.");
                if (cartItemCreateDTO == null)
                    return BadRequest("Cart item data is required.");

                var cartItem = await _service.AddCartItemAsync(userId, cartItemCreateDTO);
                var cartItemDTO = _mapper.Map<CartItemDTO>(cartItem);

                return StatusCode(201, cartItemDTO);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while adding the cart item: {ex.Message}");
            }
        }

        [HttpPut("{cartItemId}")]
        public async Task<ActionResult<ProductDTO>> UpdateCartItem(int cartItemId, [FromBody] CartItemUpdateDTO cartItemUpdateDTO) {
            try {
                if (cartItemId <= 0)
                    return BadRequest("Invalid cart item ID.");
                if (cartItemUpdateDTO == null)
                    return BadRequest("Cart item data is required.");

                var cartItem = await _service.UpdateCartItemAsync(cartItemId, cartItemUpdateDTO);
                if (cartItem == null) {
                    return NotFound($"Cart item with ID {cartItemId} was not found.");
                }

                var cartItemDTO = _mapper.Map<CartItemDTO>(cartItem);
                return Ok(cartItemDTO);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while updating the cart item: {ex.Message}");
            }
        }

        [HttpDelete("{cartItemId}")]
        public async Task<ActionResult> DeleteCartItem(int cartItemId) {
            try {
                if (cartItemId <= 0)
                    return BadRequest("Invalid cart item ID.");

                bool deleteResult = await _service.DeleteCartItemAsync(cartItemId);
                if (!deleteResult) {
                    return NotFound($"Cart item with ID {cartItemId} was not found.");
                }

                return Ok($"Cart item with ID {cartItemId} has been deleted.");
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while deleting the cart item: {ex.Message}");
            }
        }
    }
}
