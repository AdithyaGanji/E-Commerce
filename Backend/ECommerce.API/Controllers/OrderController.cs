using AutoMapper;
using ECommerce.Application.DTOs.Order;
using ECommerce.Application.Services;
using Microsoft.AspNetCore.Mvc;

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

        [HttpGet("{userId}")]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetAllOrders(int userId) {
            try {
                if (userId <= 0)
                    return BadRequest("Invalid user ID.");

                var orders = await _orderService.GetAllOrdersAsync(userId);
                if (orders == null) {
                    return NotFound($"User with ID {userId} not found.");
                }

                var orderDTOs = _mapper.Map<IEnumerable<OrderDTO>>(orders);
                return Ok(orderDTOs);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while retrieving orders: {ex.Message}");
            }
        }

        [HttpPost("{userId}")]
        public async Task<ActionResult<OrderDTO>> CreateOrder(int userId) {
            try {
                if (userId <= 0)
                    return BadRequest("Invalid user ID.");

                var order = await _orderService.CreateOrderAsync(userId);
                if (order == null) {
                    return NotFound($"User with ID {userId} not found.");
                }

                var orderDTO = _mapper.Map<OrderDTO>(order);
                return StatusCode(201, orderDTO);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while creating the order: {ex.Message}");
            }
        }
    }
}
