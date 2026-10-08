using BCrypt.Net;
using ECommerce.Application.DTOs.User;
using ECommerce.Application.Repositories;
using ECommerce.Domain.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ECommerce.Application.Services {
    public class UserService {
        private readonly UserRepository _repository;
        private readonly IConfiguration _configuration;
        public UserService(UserRepository userRepository, IConfiguration configuration) {
            _repository = userRepository;
            _configuration = configuration;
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

            var token = GenerateJwtToken(existingUser);
            var userLoginResponse = new UserLoginResponseDTO {
                Name = existingUser.Name,
                Email = existingUser.Email,
                Role = existingUser.Role.ToString(),
                Token = token
            };

            return userLoginResponse;
        }

        public async Task<bool> DeleteUserAsync(User user) {
            var existingUser = await _repository.GetUserByIdAsync(user.Id);
            if (existingUser == null)
                return false;

            await _repository.DeleteUserAsync(user);
            return true;
        }

        // --- HELPERS ---
        private string HashPassword(string password) {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private string GenerateJwtToken(User user) {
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
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
