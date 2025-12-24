using Data_Access_Layer.Repositories;
using FundooModel.DTOs;
using FundooModel.Entities;
using Model_Layer.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;

namespace Business_Logic_Layer
{
    public class UserService : IUserServices
    {
        private readonly IuserRepositories _repo;
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService; // ✅ ADDED

        // ✅ CONSTRUCTOR FIXED
        public UserService(
            IuserRepositories repo,
            IConfiguration config,
            IEmailService emailService)
        {
            _repo = repo;
            _config = config;
            _emailService = emailService;
        }

        // ================= REGISTER =================
        public RegisterResponseDTO Register(RegisterRequestDTO dto)
        {
            if (_repo.GetByEmail(dto.Email) != null)
                throw new Exception("Email already exists");

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow,
                ChangedAt = DateTime.UtcNow
            };

            _repo.Add(user);

            _emailService.SendWelcomeEmail(user.Email, user.FirstName);

            return new RegisterResponseDTO
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                CreatedAt = user.CreatedAt,
                Message = "Registration successful"
            };
        }

        public LoginResponseDTO Login(LoginRequestDTO dto)
        {
            var user = _repo.GetByEmail(dto.Email);
            if (user == null)
                throw new Exception("Invalid credentials");

            bool isValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!isValid)
                throw new Exception("Invalid credentials");

            string token = GenerateJwtToken(user);

            return new LoginResponseDTO
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Token = token,
                Message = "Login successful"
            };
        }

        public IEnumerable<UserResponseDTO> GetAllUsers()
        {
            return _repo.GetAll().Select(u => new UserResponseDTO
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                CreatedAt = u.CreatedAt
            });
        }

        public UserResponseDTO GetUserById(Guid id)
        {
            var user = _repo.GetById(id);
            if (user == null) return null;

            return new UserResponseDTO
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            };
        }

        public bool DeleteUser(Guid id)
        {
            return _repo.Delete(id);
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("FirstName", user.FirstName)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["JwtSettings:Key"])
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    int.Parse(_config["JwtSettings:ExpiryMinutes"])
                ),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        List<UserResponseDTO> IUserServices.GetAllUsers()
        {
            throw new NotImplementedException();
        }
    }
}
