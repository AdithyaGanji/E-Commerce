using AutoMapper;
using ECommerce.Application.DTOs.Order;
using ECommerce.Application.Exceptions.NotFound;
using ECommerce.Application.Exceptions.Validations;
using ECommerce.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace ECommerce.API.Controllers {
    [ApiController]
    [Route("api/orders")]
    public class OrderController : ControllerBase {
        private readonly OrderService _orderService;
        private readonly IMapper _mapper;
        public OrderController(OrderService orderService, IMapper mapper) {
            _orderService = orderService;
            _mapper = mapper;
        }

        [Authorize]
        [HttpGet()]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetAllOrders() {
            try {
                var userId = int.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier)!.Value
                );

                if (userId <= 0)
                    return BadRequest("Invalid user ID.");

                var orders = await _orderService.GetAllOrdersAsync(userId);
                if (orders == null) {
                    return NotFound($"User with ID {userId} not found.");
                }

                var orderDTOs = _mapper.Map<IEnumerable<OrderDTO>>(orders);
                return Ok(orderDTOs);
            } 
            catch (UserNotFoundException ex) {
                return StatusCode(404, ex.Message);
            } 
            catch (Exception ex) {
                return StatusCode(500, $"An error occurred while retrieving orders: {ex.Message}");
            }
        }

        [Authorize]
        [HttpPost()]
        public async Task<ActionResult<OrderDTO>> CreateOrder([FromBody] OrderCreateDTO orderCreateDTO) {
            try {
                var userId = int.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier)!.Value
                );

                if (userId <= 0)
                    return BadRequest("Invalid user ID.");

                if (orderCreateDTO == null)
                    return BadRequest("Order data is required.");

                if (string.IsNullOrWhiteSpace(orderCreateDTO.ShippingAddress))
                    return BadRequest("Shipping address is required.");
                
                if (orderCreateDTO.PaymentMethodId <= 0)
                    return BadRequest("Invalid payment method ID.");

                var order = await _orderService.CreateOrderAsync(userId, orderCreateDTO);
                if (order == null) {
                    return NotFound($"User with ID {userId} not found.");
                }

                var orderDTO = _mapper.Map<OrderDTO>(order);
                return StatusCode(201, orderDTO);
            } 
            catch (UserNotFoundException ex) {
                return StatusCode(404, ex.Message);
            } 
            catch (InvalidPaymentMethodException ex) {
                return StatusCode(400, ex.Message);
            } 
            catch (EmptyCartException ex) {
                return StatusCode(400, ex.Message);
            } 
            catch (InsufficientStockException ex) {
                return StatusCode(400, ex.Message);
            } 
            catch (Exception ex) {
                return StatusCode(500, $"An error occurred while creating the order: {ex.Message}");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/status")]
        public async Task<ActionResult<OrderDTO>> UpdateOrderStatus(int id, [FromBody] OrderStatusUpdateDTO orderStatusUpdateDTO) {
            try {
                if (orderStatusUpdateDTO == null)
                    return BadRequest("Order status data is required.");
                if (id <= 0)
                    return BadRequest("Invalid order ID.");
                if (orderStatusUpdateDTO.OrderStatusId <= 0)
                    return BadRequest("Invalid order status ID.");

                var updatedOrder = await _orderService.UpdateOrderStatusAsync(id, orderStatusUpdateDTO.OrderStatusId);
                if (updatedOrder == null) {
                    return NotFound($"Order with ID {id} not found.");
                }

                var orderDTO = _mapper.Map<OrderDTO>(updatedOrder);
                return Ok(orderDTO);
            } 
            catch (OrderNotFoundException ex) {
                return StatusCode(404, ex.Message);
            } 
            catch (InvalidOrderStatusException ex) {
                return StatusCode(400, ex.Message);
            } 
            catch (Exception ex) {
                return StatusCode(500, $"An error occurred while updating the order status: {ex.Message}");
            }
        }
    }
}
