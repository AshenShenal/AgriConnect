using AgriConnect.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using SupplierService.IServices;

namespace SupplierService.Controllers;

[ApiController]
[Route("api/supplier")]
public class SupplierController : ControllerBase
{
    private readonly ISupplierService _service;
    public SupplierController(ISupplierService service) => _service = service;

    [HttpGet("requests")]
    public async Task<IActionResult> GetRequests() => Ok(await _service.GetRequests());

    [HttpPost("inventory")]
    public async Task<IActionResult> AddInventory(CreateInventoryDto dto)
    {
        try { var item = await _service.AddInventory(dto); return CreatedAtAction(nameof(GetInventories), new { supplierId = dto.SupplierId }, item); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("inventory/{supplierId}")]
    public async Task<IActionResult> GetInventories(int supplierId) => Ok(await _service.GetInventories(supplierId));

    [HttpPost("quotations")]
    public async Task<IActionResult> SubmitQuotation(CreateQuotationDto dto)
    {
        try { var quotation = await _service.SubmitQuotation(dto); return Created(string.Empty, quotation); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("orders/{supplierId}")]
    public async Task<IActionResult> GetOrders(int supplierId) => Ok(await _service.GetOrders(supplierId));

    [HttpPut("orders/{orderId}/delivery")]
    public async Task<IActionResult> UpdateDelivery(int orderId, UpdateDeliveryDto dto)
    {
        try { return Ok(await _service.UpdateDelivery(orderId, dto)); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }
}
