using Business_Logic_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model_Layer.DTOs;
using System;
using System.Security.Claims;

namespace FundooAPP.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/collaborators")]
    public class CollaboratorController : ControllerBase
    {
        private readonly ICollaboratorService _service;

        public CollaboratorController(ICollaboratorService service)
        {
            _service = service;
        }

        private Guid GetUserId()
        {
            return Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        }

        [HttpPost]
        public IActionResult Add([FromBody] CollaboratorActionDTO dto)
        {
            return Ok(_service.Add(dto, GetUserId()));
        }

        [HttpDelete]
        public IActionResult Remove([FromBody] CollaboratorActionDTO dto)
        {
            return Ok(_service.Remove(dto, GetUserId()));
        }
    }
}
