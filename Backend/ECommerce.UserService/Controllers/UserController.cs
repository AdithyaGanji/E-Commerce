using AutoMapper;
using ECommerce.UserService.DTOs.User.RequestDTOs;
using ECommerce.UserService.DTOs.User.ResponseDTOs;
using ECommerce.UserService.Exceptions;
using ECommerce.UserService.Models;
using Microsoft.AspNetCore.Mvc;
using UserServiceClass = ECommerce.UserService.Services.UserService;

namespace ECommerce.UserService.Controllers {
    [ApiController]
    [Route("api/auth")]
    public class UserController : ControllerBase {
        private readonly UserServiceClass _service;
        private readonly IMapper _mapper;

        public UserController(UserServiceClass service, IMapper mapper) {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet("users/{id}/exists")]
        public async Task<ActionResult<bool>> DoesUserExist(int id) {
            try {
                var user = await _service.GetUserByIdAsync(id);
                return user is null ? NotFound() : NoContent();
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while retrieving the user: {ex.Message}");
            }
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserRegisterResponseDTO>> RegisterUser([FromBody] UserRegisterDTO userRegisterDTO) {
            try {
                if (userRegisterDTO == null ||
                    string.IsNullOrWhiteSpace(userRegisterDTO.Name) ||
                    string.IsNullOrWhiteSpace(userRegisterDTO.Email) ||
                    string.IsNullOrWhiteSpace(userRegisterDTO.Password)
                ) {
                    return BadRequest("User data is required.");
                }

                var existingUser = await _service.GetUserByEmailAsync(userRegisterDTO.Email);
                if (existingUser != null) {
                    return Conflict($"A user with the email '{userRegisterDTO.Email}' already exists.");
                }

                var newUser = await _service.RegisterUserAsync(userRegisterDTO);
                return StatusCode(201, _mapper.Map<UserRegisterResponseDTO>(newUser));
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while adding the user: {ex.Message}");
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserLoginResponseDTO>> LoginUser([FromBody] UserLoginDTO userLoginDTO) {
            try {
                if (userLoginDTO == null ||
                    string.IsNullOrWhiteSpace(userLoginDTO.Email) ||
                    string.IsNullOrWhiteSpace(userLoginDTO.Password)
                ) {
                    return BadRequest("User data is required.");
                }

                var response = await _service.LoginUserAsync(userLoginDTO);
                return response == null ? Unauthorized("Invalid email or password.") : Ok(response);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while logging in the user: {ex.Message}");
            }
        }

        [HttpPost("logout")]
        public async Task<ActionResult> LogoutUser([FromBody] UserLogoutDTO userLogoutDTO) {
            try {
                if (userLogoutDTO == null || string.IsNullOrEmpty(userLogoutDTO.RefreshToken)) {
                    return BadRequest("Refresh token is required.");
                }

                await _service.LogoutUserAsync(userLogoutDTO.RefreshToken);
                return Ok("User logged out successfully.");
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while logging out the user: {ex.Message}");
            }
        }

        [HttpPost("refresh-jwt")]
        public async Task<ActionResult<RefreshJWTResponseDTO>> RefreshToken([FromBody] RefreshJWTRequestDTO refreshJWTRequest) {
            try {
                if (refreshJWTRequest == null || string.IsNullOrEmpty(refreshJWTRequest.RefreshToken)) {
                    return BadRequest("Refresh token is required.");
                }

                var response = await _service.RefreshTokenAsync(refreshJWTRequest.RefreshToken);
                return Ok(response);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while refreshing the token: {ex.Message}");
            }
        }
    }
}
