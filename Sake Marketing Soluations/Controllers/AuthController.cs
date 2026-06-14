using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sake_Marketing_Soluations.Models;
using Sake_Marketing_Soluations.Services;

namespace Sake_Marketing_Soluations.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IJwtService _jwtService;

        public AuthController(IJwtService jwtService)
        {
            _jwtService = jwtService;
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody] UserLoginDto request)
        {
            if (request.Email == "admin@SakeMarketingSoluations.com" && request.Password == "Admin@Sake123")
            {
                var token = _jwtService.GenerateToken(request.Email);
                return Ok(new { Token = token });
            }

            return Unauthorized(new { Message = "Invalid Credenatials" });

        }
    }
}
