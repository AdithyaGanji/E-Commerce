using ECommerce.UserService.DTOs.User.RequestDTOs;
using ECommerce.UserService.DTOs.User.ResponseDTOs;
using ECommerce.UserService.Exceptions;
using ECommerce.UserService.Models;
using ECommerce.UserService.Repositories.Classes;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ECommerce.UserService.Services {
    public class UserService {
        private readonly UserRepository _repository;
        private readonly RefreshTokenRepository _refreshTokenRepository;
        private readonly IConfiguration _configuration;

        public UserService(
            UserRepository userRepository,
            RefreshTokenRepository refreshTokenRepository,
            IConfiguration configuration
        ) {
            _repository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _configuration = configuration;
        }

        public async Task<User?> GetUserByIdAsync(int id) {
            return await _repository.GetUserByIdAsync(id);
        }
        public async Task<User?> GetUserByEmailAsync(string email) {
            return await _repository.GetUserByEmailAsync(email);
        }

        public async Task<User> RegisterUserAsync(UserRegisterDTO userRegisterDTO) {
            var user = new User {
                Name = userRegisterDTO.Name,
                Email = userRegisterDTO.Email,
                Role = Role.Customer,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(userRegisterDTO.Password)
            };

            await _repository.RegisterUserAsync(user);
            return user;
        }

        public async Task<UserLoginResponseDTO?> LoginUserAsync(UserLoginDTO userLoginDTO) {
            var existingUser = await _repository.GetUserByEmailAsync(userLoginDTO.Email);
            if (existingUser == null || !BCrypt.Net.BCrypt.Verify(userLoginDTO.Password, existingUser.PasswordHash)) {
                return null;
            }

            var jwtToken = EncryptJWT(GenerateJWT(existingUser));
            var refreshToken = GenerateRefreshToken();

            await _refreshTokenRepository.AddRefreshTokenAsync(new RefreshToken {
                UserId = existingUser.Id,
                TokenHash = HashRefreshToken(refreshToken),
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            });

            return new UserLoginResponseDTO {
                Name = existingUser.Name,
                Email = existingUser.Email,
                Role = existingUser.Role.ToString(),
                JWT = jwtToken,
                RefreshToken = refreshToken
            };
        }

        public async Task LogoutUserAsync(string refreshToken) {
            var existingRefreshToken = await _refreshTokenRepository.GetRefreshTokenByHashAsync(
                HashRefreshToken(refreshToken)
            );

            if (existingRefreshToken == null) {
                throw new RefreshTokenNotFoundException("Refresh token not found.");
            }

            if (await _repository.GetUserByIdAsync(existingRefreshToken.UserId) == null) {
                throw new UserNotFoundException("No user associated with the refresh token.");
            }

            await _refreshTokenRepository.DeleteRefreshTokenAsync(existingRefreshToken);
        }

        public async Task<RefreshJWTResponseDTO> RefreshTokenAsync(string refreshToken) {
            var existingRefreshToken = await _refreshTokenRepository.GetRefreshTokenByHashAsync(
                HashRefreshToken(refreshToken)
            );

            if (existingRefreshToken == null) {
                throw new RefreshTokenNotFoundException("Refresh token not found.");
            }

            var user = await _repository.GetUserByIdAsync(existingRefreshToken.UserId);
            if (user == null) {
                throw new UserNotFoundException("No user associated with the refresh token.");
            }

            return new RefreshJWTResponseDTO {
                JWT = EncryptJWT(GenerateJWT(user))
            };
        }

        // --- HELPERS ---
        private string GenerateJWT(User user) {
            var claims = new[] {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string EncryptJWT(string token) {
            var keyBytes = Convert.FromBase64String(_configuration["Jwt:EncryptionKey"]!);
            var encryptionKey = new SymmetricSecurityKey(keyBytes);
            var credentials = new EncryptingCredentials(
                encryptionKey,
                "dir",
                SecurityAlgorithms.Aes256CbcHmacSha512
            );

            return new JsonWebTokenHandler().EncryptToken(token, credentials);
        }

        private static string GenerateRefreshToken() {
            var randomBytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(randomBytes);
        }

        private static string HashRefreshToken(string refreshToken) {
            var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken));
            return Convert.ToBase64String(hashBytes);
        }
    }
}
