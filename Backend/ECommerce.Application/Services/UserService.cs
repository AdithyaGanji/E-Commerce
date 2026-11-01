using BCrypt.Net;
using ECommerce.Application.DTOs.User;
using ECommerce.Application.DTOs.User.RequestDTOs;
using ECommerce.Application.DTOs.User.ResponseDTOs;
using ECommerce.Application.Exceptions.NotFound;
using ECommerce.Application.Repositories;
using ECommerce.Domain.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ECommerce.Application.Services {
    public class UserService {
        private readonly UserRepository _repository;
        private readonly RefreshTokenRepository _refreshTokenRepository;
        private readonly IConfiguration _configuration;
        public UserService(UserRepository userRepository, IConfiguration configuration, RefreshTokenRepository refreshTokenRepository) {
            _repository = userRepository;
            _configuration = configuration;
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task<User?> GetUserByIdAsync(int id) {
            return await _repository.GetUserByIdAsync(id);
        }

        public async Task<User?> GetUserByEmailAsync(string email) {
            return await _repository.GetUserByEmailAsync(email);
        }

        public async Task<User> RegisterUserAsync(UserRegisterDTO userRegisterDTO) {
            var passwordHash = HashPassword(userRegisterDTO.Password);

            User user = new() {
                Name = userRegisterDTO.Name,
                Email = userRegisterDTO.Email,
                Role = Role.Customer,
                PasswordHash = passwordHash
            };

            await _repository.RegisterUserAsync(user);
            return user;
        }

        public async Task<UserLoginResponseDTO?> LoginUserAsync(UserLoginDTO userLoginDTO) {
            var existingUser = await _repository.GetUserByEmailAsync(userLoginDTO.Email);
            if (existingUser == null)
                return null;

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(userLoginDTO.Password, existingUser.PasswordHash);
            if (!isPasswordValid)
                return null;

            var jwtToken = GenerateJWT(existingUser);
            var encryptedJWTToken = EncryptJWT(jwtToken);

            var refreshToken = GenerateRefreshToken();
            var refreshTokenHash = HashRefreshToken(refreshToken);

            var refreshTokenEntity = new RefreshToken {
                UserId = existingUser.Id,
                TokenHash = refreshTokenHash,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };
            await _refreshTokenRepository.AddRefreshTokenAsync(refreshTokenEntity);

            var userLoginResponse = new UserLoginResponseDTO {
                Name = existingUser.Name,
                Email = existingUser.Email,
                Role = existingUser.Role.ToString(),
                JWT = encryptedJWTToken,
                RefreshToken = refreshToken
            };

            return userLoginResponse;
        }

        public async Task LogoutUserAsync(string refreshToken) {
            // Dehash the refresh token
            var refreshTokenHash = HashRefreshToken(refreshToken);

            var existingRefreshToken = await _refreshTokenRepository.GetRefreshTokenByHashAsync(refreshTokenHash);
            if (existingRefreshToken == null) {
                throw new RefreshTokenNotFoundException("Refresh token not found.");
            }

            var user = await _repository.GetUserByIdAsync(existingRefreshToken.UserId);
            if (user == null) {
                throw new UserNotFoundException("No user associated with the refresh token.");
            }

            await _refreshTokenRepository.DeleteRefreshTokenAsync(existingRefreshToken);
        }

        public async Task<bool> DeleteUserAsync(User user) {
            var existingUser = await _repository.GetUserByIdAsync(user.Id);
            if (existingUser == null)
                return false;

            await _repository.DeleteUserAsync(user);
            return true;
        }

        public async Task<RefreshJWTResponseDTO?> RefreshTokenAsync(string refreshToken) {
            // Dehash the refresh token
            var refreshTokenHash = HashRefreshToken(refreshToken);

            var existingRefreshToken = await _refreshTokenRepository.GetRefreshTokenByHashAsync(refreshTokenHash);
            if (existingRefreshToken == null) {
                throw new RefreshTokenNotFoundException("Refresh token not found.");
            }
           
            var user = await _repository.GetUserByIdAsync(existingRefreshToken.UserId);
            if (user == null) {
                throw new UserNotFoundException("No user associated with the refresh token.");
            }

            // Generate a new JWT and encrypt it
            var newJwtToken = GenerateJWT(user);
            var encryptedNewJwtToken = EncryptJWT(newJwtToken);

            return new RefreshJWTResponseDTO {
                JWT = encryptedNewJwtToken
            };
        }

        // --- HELPERS ---
        private string HashPassword(string password) {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public string GenerateJWT(User user) {
            var claims = new[] {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!
                )
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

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
            var encryptionKeyString = _configuration["Jwt:EncryptionKey"];
            var keyBytes = Convert.FromBase64String(encryptionKeyString!);
            var encryptionKey = new SymmetricSecurityKey(keyBytes);

            var encryptionCredentials = new EncryptingCredentials(
                encryptionKey,
                "dir",
                SecurityAlgorithms.Aes256CbcHmacSha512
            );

            var handler = new JsonWebTokenHandler();

            string encryptedJwt = handler.EncryptToken(
                token,
                encryptionCredentials
            );

            return encryptedJwt;
        }

        private string GenerateRefreshToken() {
            var randomBytes = new byte[64];
            using (var rng = RandomNumberGenerator.Create()) {
                rng.GetBytes(randomBytes);
            }

            return Convert.ToBase64String(randomBytes);
        }

        private string HashRefreshToken(string refreshToken) {
            var hashBytes = SHA256.HashData(
                Encoding.UTF8.GetBytes(refreshToken)
            );

            return Convert.ToBase64String(hashBytes);
        }
    }
}
