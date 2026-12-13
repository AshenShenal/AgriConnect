using AgriConnect.Shared.Data;
using AgriConnect.Shared.DTOs;
using AgriConnect.Shared.Entities;
using FarmerService.IServices;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Services;

public class CropListingService : ICropListingService
{
    private readonly ApplicationDbContext _context;
    public CropListingService(ApplicationDbContext context) => _context = context;

    public async Task<CropListingResponseDto> CreateCropListingAsync(CreateCropListingDto dto)
    {
        if (!await _context.Farmers.AnyAsync(x => x.FarmerId == dto.FarmerId))
            throw new ArgumentException("Farmer not found.");
        if (dto.HarvestDate == default || dto.HarvestDate.Date > DateTime.Today)
            throw new ArgumentException("Invalid harvest date.");

        var listing = new CropListing
        {
            FarmerId = dto.FarmerId,
            CropName = dto.CropName,
            Quantity = dto.Quantity,
            PricePerKg = dto.PricePerKg,
            Location = dto.Location,
            HarvestDate = dto.HarvestDate,
            Status = "Available"
        };
        _context.CropListings.Add(listing);
        await _context.SaveChangesAsync();
        return Map(listing);
    }

    public async Task<List<CropListingResponseDto>> GetAllCropListingsAsync() =>
        (await _context.CropListings.AsNoTracking().ToListAsync()).Select(Map).ToList();

    public async Task<List<CropListingResponseDto>> GetCropListingsByFarmerAsync(int farmerId) =>
        (await _context.CropListings.AsNoTracking().Where(x => x.FarmerId == farmerId).ToListAsync()).Select(Map).ToList();

    public async Task<CropListingResponseDto?> GetCropListingByIdAsync(int id)
    {
        var listing = await _context.CropListings.AsNoTracking().FirstOrDefaultAsync(x => x.CropListingId == id);
        return listing == null ? null : Map(listing);
    }

    private static CropListingResponseDto Map(CropListing x) => new()
    {
        CropListingId = x.CropListingId,
        FarmerId = x.FarmerId,
        CropName = x.CropName,
        Quantity = x.Quantity,
        PricePerKg = x.PricePerKg,
        Location = x.Location,
        HarvestDate = x.HarvestDate,
        Status = x.Status,
        CreatedAt = x.CreatedAt
    };
}
