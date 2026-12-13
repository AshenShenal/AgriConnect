using System.Linq.Expressions;
using AgriConnect.Shared.Data;
using AgriConnect.Shared.DTOs;
using AgriConnect.Shared.Entities;
using FarmerService.IServices;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Services;

public class SupplyRequestService : ISupplyRequestService
{
    private readonly ApplicationDbContext _context;

    private static readonly Expression<Func<SupplyRequest, SupplyRequestResponseDto>> RequestProjection =
        request => new SupplyRequestResponseDto(
            request.SupplyRequestId,
            request.FarmerId,
            request.ItemName,
            request.Quantity,
            request.DeliveryLocation,
            request.PreferredDate,
            request.Status,
            request.CreatedAt,
            request.Farmer == null
                ? null
                : new SupplyRequestFarmerDto(request.Farmer.FarmerId, request.Farmer.FullName));

    public SupplyRequestService(ApplicationDbContext context) => _context = context;

    public Task<List<SupplyRequestResponseDto>> GetAllRequests() =>
        _context.SupplyRequests.AsNoTracking().Select(RequestProjection).ToListAsync();

    public Task<SupplyRequestResponseDto?> GetRequestById(int id) =>
        _context.SupplyRequests.AsNoTracking()
            .Where(x => x.SupplyRequestId == id)
            .Select(RequestProjection)
            .FirstOrDefaultAsync();

    public async Task<SupplyRequest> CreateRequest(CreateSupplyRequestDto dto)
    {
        if (!await _context.Farmers.AnyAsync(x => x.FarmerId == dto.FarmerId))
            throw new ArgumentException("Farmer does not exist.");
        if (dto.PreferredDate.Date < DateTime.Today)
            throw new ArgumentException("Preferred date cannot be in the past.");

        var request = new SupplyRequest
        {
            FarmerId = dto.FarmerId,
            ItemName = dto.ItemName,
            Quantity = dto.Quantity,
            DeliveryLocation = dto.DeliveryLocation,
            PreferredDate = dto.PreferredDate,
            Status = "Pending"
        };
        _context.SupplyRequests.Add(request);
        await _context.SaveChangesAsync();
        return request;
    }

    public Task<List<QuotationResponseDto>> GetQuotations(int supplyRequestId) =>
        _context.Quotations.AsNoTracking()
            .Where(x => x.SupplyRequestId == supplyRequestId)
            .Select(x => new QuotationResponseDto(
                x.QuotationId,
                x.SupplyRequestId,
                x.SupplierId,
                x.UnitPrice,
                x.Quantity,
                x.TotalAmount,
                x.Notes,
                x.Status,
                x.CreatedAt,
                x.Supplier == null
                    ? null
                    : new QuotationSupplierDto(x.Supplier.SupplierId, x.Supplier.CompanyName)))
            .ToListAsync();

    public async Task<Order> SelectQuotation(CreateOrderDto dto)
    {
        var quotation = await _context.Quotations.FindAsync(dto.QuotationId);
        if (quotation == null) throw new ArgumentException("Quotation not found.");
        if (!await _context.Farmers.AnyAsync(x => x.FarmerId == dto.FarmerId))
            throw new ArgumentException("Farmer not found.");
        if (quotation.Status == "Selected")
            throw new ArgumentException("Quotation has already been selected.");

        var order = new Order
        {
            QuotationId = quotation.QuotationId,
            FarmerId = dto.FarmerId,
            SupplierId = quotation.SupplierId,
            TotalAmount = quotation.TotalAmount,
            Status = "Pending"
        };
        quotation.Status = "Selected";
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public Task<List<Order>> GetOrders(int farmerId) =>
        _context.Orders.AsNoTracking()
            .Include(x => x.Delivery)
            .Include(x => x.Quotation)
            .Where(x => x.FarmerId == farmerId)
            .ToListAsync();

    public Task<Delivery?> GetDelivery(int orderId) =>
        _context.Deliveries.AsNoTracking().FirstOrDefaultAsync(x => x.OrderId == orderId);
}
