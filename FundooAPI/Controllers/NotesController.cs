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
    [Route("api/notes")]
    public class NotesController : ControllerBase
    {
        private readonly INoteService _service;

        public NotesController(INoteService service)
        {
            _service = service;
        }

        private Guid GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null)
                throw new UnauthorizedAccessException("User not authenticated");

            return Guid.Parse(claim.Value);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateNoteDTO dto)
        {
            return Ok(_service.Create(dto, GetUserId()));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll(GetUserId()));
        }

        [HttpDelete("{noteId}")]
        public IActionResult Trash(Guid noteId)
        {
            return Ok(_service.MoveToTrash(noteId, GetUserId()));
        }
    }
}
