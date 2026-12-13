
using AgriConnect.Shared.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FarmerService.IServices
{
    public interface ICropListingService
    {
        Task<CropListingResponseDto> CreateCropListingAsync(
            CreateCropListingDto dto);

        Task<List<CropListingResponseDto>> GetAllCropListingsAsync();

        Task<List<CropListingResponseDto>> GetCropListingsByFarmerAsync(
            int farmerId);

        Task<CropListingResponseDto?> GetCropListingByIdAsync(
            int cropListingId);
    }
}
