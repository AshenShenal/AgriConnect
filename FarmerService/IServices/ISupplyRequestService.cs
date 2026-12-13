
using AgriConnect.Shared.DTOs;
using AgriConnect.Shared.Entities;

namespace FarmerService.IServices
{
    public interface ISupplyRequestService
    {
        Task<List<SupplyRequestResponseDto>> GetAllRequests();

        Task<SupplyRequestResponseDto?> GetRequestById(int id);

        Task<SupplyRequest> CreateRequest(
            CreateSupplyRequestDto dto);

        Task<List<QuotationResponseDto>> GetQuotations(int supplyRequestId);
        Task<Order> SelectQuotation(CreateOrderDto dto);
        Task<List<Order>> GetOrders(int farmerId);
        Task<Delivery?> GetDelivery(int orderId);
    }
}
