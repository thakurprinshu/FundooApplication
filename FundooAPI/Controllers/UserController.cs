using Business_Logic_Layer;
using Model_Layer.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace FundooAPP.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserServices _service;

        public UsersController(IUserServices service)
        {
            _service = service;
        }


        [AllowAnonymous]
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequestDTO dto)
        {
            return Ok(_service.Register(dto));
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestDTO dto)
        {
            return Ok(_service.Login(dto));
        }
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public IActionResult ForgotPassword([FromBody] ForgotPasswordRequestDTO dto)
        {
            _service.ForgotPassword(dto.Email);
            return Ok("Reset password link sent to email");
        }
        [HttpPost("reset-password")]
        [AllowAnonymous]
        public IActionResult ResetPassword([FromBody] ResetPasswordDTO dto)
        {
            _service.ResetPassword(dto.Token, dto.NewPassword, dto.ConfirmPassword);
            return Ok("Password reset successful");
        }


        [Authorize]
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAllUsers());
        }

        [Authorize]
        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var user = _service.GetUserById(id);
            return user == null ? NotFound("User not found") : Ok(user);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            bool deleted = _service.DeleteUser(id);
            if (!deleted)
                return NotFound("User not found");

            return Ok("User deleted successfully");
        }
    }
}
