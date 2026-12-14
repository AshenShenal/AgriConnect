
using AgriConnect.Shared.DTOs;
using FarmerService.IServices;
using Microsoft.AspNetCore.Mvc;

namespace FarmerService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CropListingController : ControllerBase
    {
        private readonly ICropListingService _cropListingService;

        public CropListingController(
            ICropListingService cropListingService)
        {
            _cropListingService = cropListingService;
        }

        // Create a crop listing
        [HttpPost]
        public async Task<IActionResult> CreateCropListing(
            CreateCropListingDto dto)
        {
            try
            {
                var result = await _cropListingService
                    .CreateCropListingAsync(dto);

                return CreatedAtAction(
                    nameof(GetCropListingById),
                    new { id = result.CropListingId },
                    result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Get all crop listings
        [HttpGet]
        public async Task<IActionResult> GetAllCropListings()
        {
            var result = await _cropListingService
                .GetAllCropListingsAsync();

            return Ok(result);
        }

        // Get crop listings by farmer ID
        [HttpGet("farmer/{farmerId}")]
        public async Task<IActionResult> GetCropListingsByFarmer(
            int farmerId)
        {
            var result = await _cropListingService
                .GetCropListingsByFarmerAsync(farmerId);

            return Ok(result);
        }

        // Get crop listing by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCropListingById(int id)
        {
            var result = await _cropListingService
                .GetCropListingByIdAsync(id);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "Crop listing not found"
                });
            }

            return Ok(result);
        }
    }
}
