using AgriConnect.Shared.DTOs;
using AgriConnect.Shared.Entities;

namespace AdminService.IServices;

public interface IAdminService
{
    Task<User> CreateUser(CreateUserDto dto);
    Task<List<User>> GetUsers();
    Task<User> SetUserActive(int userId, bool isActive);
    Task<object> GetStatistics();
}
