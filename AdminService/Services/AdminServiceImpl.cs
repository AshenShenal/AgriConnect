using AdminService.IServices;
using AgriConnect.Shared.Data;
using AgriConnect.Shared.DTOs;
using AgriConnect.Shared.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Services;

public class AdminServiceImpl : IAdminService
{
    private readonly ApplicationDbContext _context;
    public AdminServiceImpl(ApplicationDbContext context) => _context = context;

    public async Task<User> CreateUser(CreateUserDto dto)
    {
        var allowedRoles = new[] { "Farmer", "Supplier", "AgricultureOfficer", "Admin" };
        if (!allowedRoles.Contains(dto.Role)) throw new ArgumentException("Invalid role.");
        if (await _context.Users.AnyAsync(x => x.Email == dto.Email))
            throw new ArgumentException("Email already registered.");

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Phone = dto.Phone,
            Address = dto.Address,
            Role = dto.Role
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        if (dto.Role == "Farmer")
            _context.Farmers.Add(new Farmer { UserId = user.UserId, FullName = dto.FullName, Email = dto.Email, Password = user.PasswordHash, Phone = dto.Phone, Address = dto.Address });
        else if (dto.Role == "Supplier")
            _context.Suppliers.Add(new Supplier { UserId = user.UserId, CompanyName = dto.FullName, Email = dto.Email, Phone = dto.Phone, Address = dto.Address });
        else if (dto.Role == "AgricultureOfficer")
            _context.AgricultureOfficers.Add(new AgricultureOfficer { UserId = user.UserId, FullName = dto.FullName, Email = dto.Email, Phone = dto.Phone });
        await _context.SaveChangesAsync();
        return user;
    }

    public Task<List<User>> GetUsers() =>
        _context.Users.AsNoTracking().OrderByDescending(x => x.CreatedAt).ToListAsync();

    public async Task<User> SetUserActive(int userId, bool isActive)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) throw new ArgumentException("User not found.");
        user.IsActive = isActive;
        user.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<object> GetStatistics() => new
    {
        Users = await _context.Users.CountAsync(),
        Farmers = await _context.Farmers.CountAsync(),
        Suppliers = await _context.Suppliers.CountAsync(),
        Requests = await _context.SupplyRequests.CountAsync(),
        Quotations = await _context.Quotations.CountAsync(),
        Orders = await _context.Orders.CountAsync()
    };
}
