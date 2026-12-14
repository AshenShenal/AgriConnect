using AgriConnect.Shared.DTOs;
using AgriConnect.Shared.Entities;

namespace OfficerService.IServices;

public interface IOfficerService
{
    Task<List<SupplyRequest>> GetPendingRequests();
    Task<RequestVerification> VerifyRequest(VerifyRequestDto dto);
}
