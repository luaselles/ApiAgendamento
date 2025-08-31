using MeetingPlusAPI.DTOs;
using System.Threading.Tasks;

namespace MeetingPlusAPI.Services
{
    public interface IAuthService
    {
        Task<AuthResult> RegisterAsync(AdminRegisterDto registerDto);
        Task<AuthResult> LoginAsync(AdminLoginDto loginDto);
        Task<string> GenerateTokenAsync(AdminLoginDto loginDto);
        Task<bool> ValidateUserAsync(AdminLoginDto loginDto);
    }
}
