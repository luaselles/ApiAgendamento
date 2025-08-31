using Microsoft.AspNetCore.Mvc;
using MeetingPlusAPI.Services;
using MeetingPlusAPI.DTOs;

namespace MeetingPlusAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AdminController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(AdminRegisterDto dto) =>
            Ok(await _authService.RegisterAsync(dto));

        [HttpPost("login")]
        public async Task<IActionResult> Login(AdminLoginDto dto) =>
            Ok(await _authService.LoginAsync(dto));
    }
}
