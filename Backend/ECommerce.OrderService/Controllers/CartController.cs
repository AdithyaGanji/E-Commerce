using AutoMapper;
using ECommerce.OrderService.DTOs;
using ECommerce.OrderService.Exceptions.NotFound;
using ECommerce.OrderService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.OrderService.Controllers {
    [ApiController]
    [Route("api/cart")]
    public class CartController : ControllerBase {
        private readonly CartService _service;
        private readonly IMapper _mapper;

        public CartController(CartService service, IMapper mapper) {
            _service = service;
            _mapper = mapper;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<CartDTO>> GetCartByUserId() {
            try {
                var userId = GetUserId();
                if (userId <= 0) {
                    return BadRequest("Invalid user ID.");
                }

                var cart = await _service.GetCartByUserIdAsync(userId);
                return cart == null ? NotFound($"Cart for user ID {userId} was not found.") : Ok(_mapper.Map<CartDTO>(cart));
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while retrieving the cart: {ex.Message}");
            }
        }

        [Authorize]
        [HttpPost("items")]
        public async Task<ActionResult<CartItemDTO>> AddCartItem([FromBody] CartItemCreateDTO cartItemCreateDTO) {
            try {
                var userId = GetUserId();
                if (userId <= 0) {
                    return BadRequest("Invalid user ID.");
                }

                if (cartItemCreateDTO == null) {
                    return BadRequest("Cart item data is required.");
                }

                if (cartItemCreateDTO.ProductId <= 0) {
                    return BadRequest("Invalid product ID.");
                }

                if (cartItemCreateDTO.Quantity <= 0) {
                    return BadRequest("Quantity must be greater than zero.");
                }

                var cartItem = await _service.AddCartItemAsync(userId, cartItemCreateDTO);
                return StatusCode(201, _mapper.Map<CartItemDTO>(cartItem));
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while adding the cart item: {ex.Message}");
            }
        }

        [Authorize]
        [HttpPut("items/{id}")]
        public async Task<ActionResult<CartDTO>> UpdateCartItem(int id, [FromBody] CartItemUpdateDTO cartItemUpdateDTO) {
            try {
                var userId = GetUserId();
                if (id <= 0) {
                    return BadRequest("Invalid cart item ID.");
                }

                if (cartItemUpdateDTO == null) {
                    return BadRequest("Cart item data is required.");
                }

                if (cartItemUpdateDTO.Quantity <= 0) {
                    return BadRequest("Quantity must be greater than zero.");
                }

                var cart = await _service.UpdateCartItemAsync(userId, id, cartItemUpdateDTO);
                return cart == null ? NotFound($"Cart item with ID {id} was not found.") : Ok(_mapper.Map<CartDTO>(cart));
            } catch (CartNotFoundException ex) {
                return NotFound(ex.Message);
            } catch (CartItemNotFoundException ex) {
                return NotFound(ex.Message);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while updating the cart item: {ex.Message}");
            }
        }

        [Authorize]
        [HttpDelete("items/{id}")]
        public async Task<ActionResult<CartDTO>> DeleteCartItem(int id) {
            try {
                var userId = GetUserId();
                if (id <= 0) {
                    return BadRequest("Invalid cart item ID.");
                }

                var cart = await _service.DeleteCartItemAsync(userId, id);
                return cart == null ? NotFound($"Cart item with ID {id} was not found.") : Ok(_mapper.Map<CartDTO>(cart));
            } catch (CartNotFoundException ex) {
                return NotFound(ex.Message);
            } catch (CartItemNotFoundException ex) {
                return NotFound(ex.Message);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while deleting the cart item: {ex.Message}");
            }
        }

        private int GetUserId() => int.Parse(
            User.FindFirst(ClaimTypes.NameIdentifier)!.Value
        );
    }
}
