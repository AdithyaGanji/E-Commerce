using AutoMapper;
using ECommerce.Application.DTOs.Cart;
using ECommerce.Application.DTOs.CartItem;
using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Services;
using ECommerce.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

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

        [Authorize]
        [HttpGet()]
        public async Task<ActionResult<CartDTO>> GetCartByUserId() {
            try {
                var userId = int.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier)!.Value
                );

                if (userId <= 0)
                    return BadRequest("Invalid user ID.");

                var cart = await _service.GetCartByUserIdAsync(userId);
                if (cart == null) {
                    return NotFound($"Cart for user ID {userId} was not found.");
                }

                var cartDTO = _mapper.Map<CartDTO>(cart);
                return Ok(cartDTO);
            } catch (UserNotFoundException ex) {
                return StatusCode(404, ex.Message);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while retrieving the cart: {ex.Message}");
            }
        }

        [Authorize]
        [HttpPost()]
        public async Task<ActionResult<CartItemDTO>> AddCartItem([FromBody] CartItemCreateDTO cartItemCreateDTO) {
            try {
                var userId = int.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier)!.Value
                );

                if (userId <= 0)
                    return BadRequest("Invalid user ID.");

                if (cartItemCreateDTO == null)
                    return BadRequest("Cart item data is required.");
                if (cartItemCreateDTO.ProductId <= 0)
                    return BadRequest("Invalid product ID.");
                if (cartItemCreateDTO.Quantity <= 0)
                    return BadRequest("Quantity must be greater than zero.");

                var cartItem = await _service.AddCartItemAsync(userId, cartItemCreateDTO);
                var cartItemDTO = _mapper.Map<CartItemDTO>(cartItem);

                return StatusCode(201, cartItemDTO);
            } catch (UserNotFoundException ex) {
                return StatusCode(404, ex.Message);
            } catch (ProductNotFoundException ex) {
                return StatusCode(404, ex.Message);
            } catch (InsufficientStockException ex) {
                return BadRequest(ex.Message);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while adding the cart item: {ex.Message}");
            }
        }

        [Authorize()]
        [HttpPut("{cartItemId}")]
        public async Task<ActionResult<ProductDTO>> UpdateCartItem(int cartItemId, [FromBody] CartItemUpdateDTO cartItemUpdateDTO) {
            try {
                var userId = int.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier)!.Value
                );

                if (cartItemId <= 0)
                    return BadRequest("Invalid cart item ID.");
                if (cartItemUpdateDTO == null)
                    return BadRequest("Cart item data is required.");
                if (cartItemUpdateDTO.Quantity <= 0)
                    return BadRequest("Quantity must be greater than zero.");

                var cartItem = await _service.UpdateCartItemAsync(userId, cartItemId, cartItemUpdateDTO);
                if (cartItem == null) {
                    return NotFound($"Cart item with ID {cartItemId} was not found.");
                }

                var cartItemDTO = _mapper.Map<CartItemDTO>(cartItem);
                return Ok(cartItemDTO);
            } catch (UserNotFoundException ex) {
                return StatusCode(404, ex.Message);
            } catch (CartNotFoundException ex) {
                return StatusCode(404, ex.Message);
            } catch (CartItemNotFoundException ex) {
                return StatusCode(404, ex.Message);
            } catch (InsufficientStockException ex) {
                return BadRequest(ex.Message);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while updating the cart item: {ex.Message}");
            }
        }

        [Authorize()]
        [HttpDelete("{cartItemId}")]
        public async Task<ActionResult> DeleteCartItem(int cartItemId) {
            try {
                var userId = int.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier)!.Value
                );

                if (cartItemId <= 0)
                    return BadRequest("Invalid cart item ID.");

                bool deleteResult = await _service.DeleteCartItemAsync(userId, cartItemId);
                if (!deleteResult) {
                    return NotFound($"Cart item with ID {cartItemId} was not found.");
                }

                return Ok($"Cart item with ID {cartItemId} has been deleted.");
            } catch (UserNotFoundException ex) {
                return StatusCode(404, ex.Message);
            } catch (CartNotFoundException ex) {
                return StatusCode(404, ex.Message);
            } catch (CartItemNotFoundException ex) {
                return StatusCode(404, ex.Message);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while deleting the cart item: {ex.Message}");
            }
        }
    }
}
