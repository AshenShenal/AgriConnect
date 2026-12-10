using AgriConnect.Shared.DTOs;
using AgriConnect.Shared.Entities;

namespace SupplierService.IServices;

public interface ISupplierService
{
    Task<List<SupplyRequest>> GetRequests();
    Task<Inventory> AddInventory(CreateInventoryDto dto);
    Task<List<Inventory>> GetInventories(int supplierId);
    Task<Quotation> SubmitQuotation(CreateQuotationDto dto);
    Task<List<SupplierOrderResponseDto>> GetOrders(int supplierId);
    Task<Delivery> UpdateDelivery(int orderId, UpdateDeliveryDto dto);
}
