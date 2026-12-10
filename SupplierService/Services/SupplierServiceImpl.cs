using System.Linq.Expressions;
using AgriConnect.Shared.Data;
using AgriConnect.Shared.DTOs;
using AgriConnect.Shared.Entities;
using Microsoft.EntityFrameworkCore;
using SupplierService.IServices;

namespace SupplierService.Services;

public class SupplierServiceImpl : ISupplierService
{
    private readonly ApplicationDbContext _context;

    private static readonly Expression<Func<Order, SupplierOrderResponseDto>> OrderProjection =
        order => new SupplierOrderResponseDto(
            order.OrderId,
            order.QuotationId,
            order.FarmerId,
            order.SupplierId,
            order.TotalAmount,
            order.Status,
            order.CreatedAt,
            order.Delivery == null
                ? null
                : new SupplierDeliveryDto(
                    order.Delivery.DeliveryId,
                    order.Delivery.OrderId,
                    order.Delivery.Status,
                    order.Delivery.TrackingNumber,
                    order.Delivery.DeliveryAddress,
                    order.Delivery.EstimatedDeliveryDate,
                    order.Delivery.DeliveredAt,
                    order.Delivery.UpdatedAt));

    public SupplierServiceImpl(ApplicationDbContext context) => _context = context;

    public Task<List<SupplyRequest>> GetRequests() =>
        _context.SupplyRequests.AsNoTracking().Where(x => x.Status == "Verified" || x.Status == "Pending").ToListAsync();

    public async Task<Inventory> AddInventory(CreateInventoryDto dto)
    {
        if (!await _context.Suppliers.AnyAsync(x => x.SupplierId == dto.SupplierId))
            throw new ArgumentException("Supplier does not exist.");
        var item = new Inventory
        {
            SupplierId = dto.SupplierId,
            ItemName = dto.ItemName,
            QuantityInStock = dto.QuantityInStock,
            Unit = dto.Unit,
            UnitPrice = dto.UnitPrice
        };
        _context.Inventories.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public Task<List<Inventory>> GetInventories(int supplierId) =>
        _context.Inventories.AsNoTracking().Where(x => x.SupplierId == supplierId).ToListAsync();

    public async Task<Quotation> SubmitQuotation(CreateQuotationDto dto)
    {
        var request = await _context.SupplyRequests.FindAsync(dto.SupplyRequestId);
        if (request == null) throw new ArgumentException("Supply request not found.");
        if (!await _context.Suppliers.AnyAsync(x => x.SupplierId == dto.SupplierId))
            throw new ArgumentException("Supplier does not exist.");
        var quotation = new Quotation
        {
            SupplyRequestId = dto.SupplyRequestId,
            SupplierId = dto.SupplierId,
            UnitPrice = dto.UnitPrice,
            Quantity = dto.Quantity,
            TotalAmount = dto.UnitPrice * dto.Quantity,
            Notes = dto.Notes,
            Status = "Submitted"
        };
        _context.Quotations.Add(quotation);
        await _context.SaveChangesAsync();
        return quotation;
    }

    public Task<List<SupplierOrderResponseDto>> GetOrders(int supplierId) =>
        _context.Orders.AsNoTracking()
            .Where(x => x.SupplierId == supplierId)
            .Select(OrderProjection)
            .ToListAsync();

    public async Task<Delivery> UpdateDelivery(int orderId, UpdateDeliveryDto dto)
    {
        if (!await _context.Orders.AnyAsync(x => x.OrderId == orderId))
            throw new ArgumentException("Order not found.");
        var delivery = await _context.Deliveries.FirstOrDefaultAsync(x => x.OrderId == orderId);
        if (delivery == null)
        {
            delivery = new Delivery { OrderId = orderId };
            _context.Deliveries.Add(delivery);
        }
        delivery.Status = dto.Status;
        delivery.TrackingNumber = dto.TrackingNumber;
        delivery.EstimatedDeliveryDate = dto.EstimatedDeliveryDate;
        delivery.DeliveredAt = dto.Status.Equals("Delivered", StringComparison.OrdinalIgnoreCase) ? DateTime.UtcNow : null;
        delivery.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return delivery;
    }
}
