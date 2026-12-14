using AdminService.IServices;
using AgriConnect.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AdminService.Controllers;

[ApiController]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _service;
    public AdminController(IAdminService service) => _service = service;

    [HttpPost("users")]
    public async Task<IActionResult> CreateUser(CreateUserDto dto)
    {
        try { return Ok(await _service.CreateUser(dto)); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers() => Ok(await _service.GetUsers());

    [HttpPut("users/{userId}/active")]
    public async Task<IActionResult> SetActive(int userId, [FromQuery] bool isActive)
    {
        try { return Ok(await _service.SetUserActive(userId, isActive)); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics() => Ok(await _service.GetStatistics());
}
