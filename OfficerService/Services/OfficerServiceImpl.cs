using AgriConnect.Shared.Data;
using AgriConnect.Shared.DTOs;
using AgriConnect.Shared.Entities;
using Microsoft.EntityFrameworkCore;
using OfficerService.IServices;

namespace OfficerService.Services;

public class OfficerServiceImpl : IOfficerService
{
    private readonly ApplicationDbContext _context;
    public OfficerServiceImpl(ApplicationDbContext context) => _context = context;

    public Task<List<SupplyRequest>> GetPendingRequests() =>
        _context.SupplyRequests.AsNoTracking()
            .Where(x => x.Status == "Pending")
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

    public async Task<RequestVerification> VerifyRequest(VerifyRequestDto dto)
    {
        var request = await _context.SupplyRequests.FindAsync(dto.SupplyRequestId);
        if (request == null) throw new ArgumentException("Supply request not found.");
        if (!await _context.AgricultureOfficers.AnyAsync(x => x.AgricultureOfficerId == dto.OfficerId))
            throw new ArgumentException("Agriculture officer not found.");
        if (dto.Status != "Verified" && dto.Status != "Rejected")
            throw new ArgumentException("Status must be Verified or Rejected.");

        var verification = new RequestVerification
        {
            SupplyRequestId = dto.SupplyRequestId,
            OfficerId = dto.OfficerId,
            Status = dto.Status,
            Remarks = dto.Remarks
        };
        request.Status = dto.Status;
        _context.RequestVerifications.Add(verification);
        await _context.SaveChangesAsync();
        return verification;
    }
}
