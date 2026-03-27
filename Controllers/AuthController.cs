using JWTAuthenticateAPI.JwtHelper;
using JWTAuthenticateAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace JWTAuthenticateAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwtService;
        private readonly DatabaseContext _context;

        public AuthController(JwtService jwtService, DatabaseContext context)
        {
            _jwtService = jwtService;
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AllClass.LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == request.Username && u.IsActive);

            if (user == null)
                return Unauthorized("User not found");
            bool isValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

            if (!isValid)
                return Unauthorized("Invalid password");

            var token = _jwtService.GenerateToken(user.UserName);

            return Ok(new
            {
                Token = token,
                UserID = user.UserID,
                RoleID = user.RoleID,
                UserName = user.UserName,
                Email = user.Email
            });
        }
    }
}