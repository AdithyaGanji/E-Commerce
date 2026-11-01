using AutoMapper;
using ECommerce.Application.DTOs.User;
using ECommerce.Application.DTOs.User.RequestDTOs;
using ECommerce.Application.DTOs.User.ResponseDTOs;
using ECommerce.Application.Services;
using ECommerce.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers {
    [ApiController]
    [Route("api/auth")]
    public class UserController : ControllerBase {
        private readonly UserService _service;
        private readonly IMapper _mapper;

        public UserController(UserService service, IMapper mapper) {
            _service = service;
            _mapper = mapper;
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserRegisterResponseDTO>> RegisterUser([FromBody] UserRegisterDTO userRegisterDTO) {
            try {
                if (
                    userRegisterDTO == null ||
                    userRegisterDTO.Name == null || userRegisterDTO.Name == "" ||
                    userRegisterDTO.Email == null || userRegisterDTO.Email == "" ||
                    userRegisterDTO.Password == null || userRegisterDTO.Password == ""
                ) {
                    return BadRequest("User data is required.");
                }

                var existingUser = await _service.GetUserByEmailAsync(userRegisterDTO.Email);
                if (existingUser != null) {
                    return Conflict($"A user with the email '{userRegisterDTO.Email}' already exists.");
                }

                var newUser = await _service.RegisterUserAsync(userRegisterDTO);

                var userDTO = _mapper.Map<UserRegisterResponseDTO>(newUser);
                return StatusCode(201, userDTO);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while adding the user: {ex.Message}");
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserLoginResponseDTO>> LoginUser(UserLoginDTO userLoginDTO) {
            try {
                if (
                    userLoginDTO == null ||
                    userLoginDTO.Email == null || userLoginDTO.Email == "" ||
                    userLoginDTO.Password == null || userLoginDTO.Password == ""
                ) {
                    return BadRequest("User data is required.");
                }

                var userLoginResponse = await _service.LoginUserAsync(userLoginDTO);
                if (userLoginResponse == null) {
                    return Unauthorized("Invalid email or password.");
                }

                return Ok(userLoginResponse);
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

                var refreshJWTResponse = await _service.RefreshTokenAsync(refreshJWTRequest.RefreshToken);
                return Ok(refreshJWTResponse);
            } catch (Exception ex) {
                return StatusCode(500, $"An error occurred while refreshing the token: {ex.Message}");
            }
        }
    }
}
