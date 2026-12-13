
using AgriConnect.Shared.DTOs;

namespace FarmerService.IServices
{
    public interface IAuthService
    {
        Task<object> Register(RegisterDto dto);

        Task<object?> Login(LoginDto dto);
    }
}
