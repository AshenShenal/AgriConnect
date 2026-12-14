
using AgriConnect.Shared.DTOs;
using FarmerService.IServices;
using Microsoft.AspNetCore.Mvc;

namespace FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplyRequestController : ControllerBase
    {
        private readonly ISupplyRequestService _service;

        public SupplyRequestController(ISupplyRequestService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var requests = await _service.GetAllRequests();
            return Ok(requests);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var request = await _service.GetRequestById(id);

            if (request == null)
                return NotFound();

            return Ok(request);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateSupplyRequestDto dto)
        {
            try
            {
                var request = await _service.CreateRequest(dto);
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = request.SupplyRequestId },
                    request);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}/quotations")]
        public async Task<IActionResult> GetQuotations(int id) =>
            Ok(await _service.GetQuotations(id));

        [HttpPost("select-quotation")]
        public async Task<IActionResult> SelectQuotation(CreateOrderDto dto)
        {
            try
            {
                var order = await _service.SelectQuotation(dto);
                return Created(string.Empty, order);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("orders/{farmerId}")]
        public async Task<IActionResult> GetOrders(int farmerId) =>
            Ok(await _service.GetOrders(farmerId));

        [HttpGet("orders/{orderId}/delivery")]
        public async Task<IActionResult> GetDelivery(int orderId) =>
            Ok(await _service.GetDelivery(orderId));
    }
}
