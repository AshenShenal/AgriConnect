using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AgriConnect.Shared.Data;
using AgriConnect.Shared.DTOs;
using AgriConnect.Shared.Entities;
using FarmerService.IServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace FarmerService.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<object> Register(RegisterDto dto)
    {
        if (await _context.Users.AnyAsync(x => x.Email == dto.Email))
            throw new ArgumentException("Email already registered.");

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = passwordHash,
            Phone = dto.Phone,
            Address = dto.Address,
            Role = "Farmer"
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var farmer = new Farmer
        {
            UserId = user.UserId,
            FullName = dto.FullName,
            Email = dto.Email,
            Password = passwordHash,
            Phone = dto.Phone,
            Address = dto.Address
        };
        _context.Farmers.Add(farmer);
        await _context.SaveChangesAsync();

        return new { farmer.FarmerId, farmer.FullName, farmer.Email, Message = "Farmer registered successfully" };
    }

    public async Task<object?> Login(LoginDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email.Trim());
        if (user == null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return null;

        var role = user.Role.Trim();
        int? profileId;
        switch (role.ToUpperInvariant())
        {
            case "FARMER":
                profileId = await _context.Farmers
                    .Where(x => x.UserId == user.UserId)
                    .Select(x => (int?)x.FarmerId)
                    .FirstOrDefaultAsync();
                break;
            case "SUPPLIER":
                profileId = await _context.Suppliers
                    .Where(x => x.UserId == user.UserId)
                    .Select(x => (int?)x.SupplierId)
                    .FirstOrDefaultAsync();
                break;
            case "AGRICULTUREOFFICER":
                profileId = await _context.AgricultureOfficers
                    .Where(x => x.UserId == user.UserId)
                    .Select(x => (int?)x.AgricultureOfficerId)
                    .FirstOrDefaultAsync();
                break;
            case "ADMIN":
                profileId = user.UserId;
                break;
            default:
                return null;
        }

        if (profileId == null)
            return null;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            _configuration["Jwt:Key"] ?? "AgriConnect-Development-Key-Change-In-Production"));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, role)
        };
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ?? "AgriConnect",
            audience: _configuration["Jwt:Audience"] ?? "AgriConnectUsers",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            UserId = user.UserId,
            ProfileId = profileId.Value,
            FullName = user.FullName,
            Email = user.Email,
            Role = role
        };
    }
}
