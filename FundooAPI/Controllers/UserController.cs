using Business_Logic_Layer;
using FundooModel.DTOs;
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
