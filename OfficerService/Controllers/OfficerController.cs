using AgriConnect.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using OfficerService.IServices;

namespace OfficerService.Controllers;

[ApiController]
[Route("api/officer")]
public class OfficerController : ControllerBase
{
    private readonly IOfficerService _service;
    public OfficerController(IOfficerService service) => _service = service;

    [HttpGet("requests/pending")]
    public async Task<IActionResult> GetPending() => Ok(await _service.GetPendingRequests());

    [HttpPost("requests/verify")]
    public async Task<IActionResult> Verify(VerifyRequestDto dto)
    {
        try { return Ok(await _service.VerifyRequest(dto)); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }
}
