using Business_Logic_Layer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model_Layer.DTOs;
using System;
using System.Security.Claims;

[Authorize]
[ApiController]
[Route("api/labels")]
public class LabelController : ControllerBase
{
    private readonly ILabelService _service;

    public LabelController(ILabelService service)
    {
        _service = service;
    }

    private Guid GetUserId()
    {
        return Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
    }

    [HttpPost]
    public IActionResult Create(CreateLabelDTO dto)
    {
        return Ok(_service.Create(dto, GetUserId()));
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll(GetUserId()));
    }

    [HttpDelete("{labelId}")]
    public IActionResult Delete(Guid labelId)
    {
        return Ok(_service.Delete(labelId, GetUserId()));
    }
}
