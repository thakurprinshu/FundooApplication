using Data_Access_Layer.Repositories;
using Model_Layer.Entities;
using Model_Layer.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Logging;


namespace Business_Logic_Layer
{
    public class UserService : IUserServices
    {
        private readonly IuserRepositories _repo;
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService;
        private readonly ILogger<UserService> _logger;
        public UserService(
            IuserRepositories repo,
            IConfiguration config,
            IEmailService emailService,
            ILogger<UserService> logger)
        {
            _repo = repo;
            _config = config;
            _emailService = emailService;
            _logger = logger;
        }

        // REGISTER
        public RegisterResponseDTO Register(RegisterRequestDTO dto)
        {
            _logger.LogInformation("Register attempt for email {Email}", dto.Email);

            if (_repo.GetByEmail(dto.Email) != null)
            {
                _logger.LogWarning("Registration failed. Email already exists: {Email}", dto.Email);
                throw new Exception("Email already exists");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow,
                ChangedAt = DateTime.UtcNow
            };

            _repo.Add(user);

            _logger.LogInformation("User registered successfully. UserId: {UserId}", user.Id);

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

        // LOGIN
        public LoginResponseDTO Login(LoginRequestDTO dto)
        {
            _logger.LogInformation("Login attempt for email {Email}", dto.Email);

            var user = _repo.GetByEmail(dto.Email);
            if (user == null)
            {
                _logger.LogWarning("Login failed. User not found: {Email}", dto.Email);
                throw new Exception("Invalid credentials");
            }

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                _logger.LogWarning("Login failed. Invalid password for {Email}", dto.Email);
                throw new Exception("Invalid credentials");
            }

            _logger.LogInformation("Login successful for user {UserId}", user.Id);

            return new LoginResponseDTO
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Token = GenerateJwtToken(user),
                Message = "Login successful"
            };
        }

        // GET ALL USERS
        public IEnumerable<UserResponseDTO> GetAllUsers()
        {
            _logger.LogInformation("Fetching all users");

            var users = _repo.GetAll();

            if (!users.Any())
            {
                _logger.LogWarning("No users found in database");
            }
            else
            {
                _logger.LogInformation("Fetched {Count} users", users.Count());
            }

            return users.Select(u => new UserResponseDTO
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                CreatedAt = u.CreatedAt
            });
        }


        // GET USER BY ID
        public UserResponseDTO GetUserById(Guid id)
        {
            _logger.LogInformation("Fetching user by id {UserId}", id);

            var user = _repo.GetById(id);
            if (user == null)
            {
                _logger.LogWarning("User not found for id {UserId}", id);
                return null;
            }

            return new UserResponseDTO
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            };
        }

        // DELETE USER
        public bool DeleteUser(Guid id)
        {
            _logger.LogInformation("Delete user attempt. UserId: {UserId}", id);

            bool deleted = _repo.Delete(id);

            if (!deleted)
                _logger.LogWarning("Delete failed. User not found: {UserId}", id);
            else
                _logger.LogInformation("User deleted successfully: {UserId}", id);

            return deleted;
        }

        // FORGOT PASSWORD (SEND TOKEN IN EMAIL)
        public bool ForgotPassword(string email)
        {
            _logger.LogInformation("Forgot password requested for {Email}", email);

            var user = _repo.GetByEmail(email);
            if (user == null)
            {
                _logger.LogWarning("Forgot password failed. User not found: {Email}", email);
                return false;
            }

            var token = GenerateResetToken(user);
            _emailService.SendResetPasswordEmail(user.Email, token);

            _logger.LogInformation("Reset token sent to email for user {UserId}", user.Id);
            return true;
        }


        // RESET PASSWORD
        public bool ResetPassword(string token, string newPassword, string confirmPassword)
        {
            _logger.LogInformation("Reset password attempt");

            if (newPassword != confirmPassword)
            {
                _logger.LogWarning("Reset password failed. Password mismatch");
                throw new ArgumentException("Passwords do not match");
            }

            var principal = ValidateResetToken(token);
            if (principal == null)
            {
                _logger.LogWarning("Reset password failed. Invalid token");
                throw new UnauthorizedAccessException("Invalid or expired token");
            }

            var userId = Guid.Parse(principal.FindFirst("UserId").Value);
            var user = _repo.GetById(userId);

            if (user == null)
            {
                _logger.LogError("Reset password failed. User not found for token");
                throw new Exception("User not found");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            user.ChangedAt = DateTime.UtcNow;
            _repo.Update(user);

            _logger.LogInformation("Password reset successful for user {UserId}", user.Id);
            return true;
        }

        

        // JWT FOR LOGIN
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

            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    int.Parse(_config["JwtSettings:ExpiryMinutes"])
                ),
                signingCredentials: new SigningCredentials(
                    key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // JWT FOR RESET PASSWORD
        private string GenerateResetToken(User user)
        {
            var claims = new[]
            {
                new Claim("UserId", user.Id.ToString()),
                new Claim("Purpose", "ResetPassword")
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["JwtSettings:Key"])
            );

            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: new SigningCredentials(
                    key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // VALIDATE RESET TOKEN
        private ClaimsPrincipal ValidateResetToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_config["JwtSettings:Key"]);

            try
            {
                var principal = tokenHandler.ValidateToken(
                    token,
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = _config["JwtSettings:Issuer"],
                        ValidAudience = _config["JwtSettings:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ClockSkew = TimeSpan.Zero
                    },
                    out _);

                if (principal.FindFirst("Purpose")?.Value != "ResetPassword")
                    return null;

                return principal;
            }
            catch
            {
                return null;
            }
        }

        List<UserResponseDTO> IUserServices.GetAllUsers()
        {
            throw new NotImplementedException();
        }
    }
}
