using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserRoleProject.Data;
using UserRoleProject.Model;
using UserRoleProject.DTOs;
using BCrypt.Net;

namespace UserRoleProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        // REGISTER
        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(user);
        }

        // LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                return Unauthorized("Invalid Email");

            if (user.IsLocked)
                return Unauthorized("Account Locked");

            bool valid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

            if (!valid)
            {
                user.FailedAttempts++;

                if (user.FailedAttempts >= 3)
                    user.IsLocked = true;

                await _context.SaveChangesAsync();

                return Unauthorized("Invalid Password");
            }

            user.FailedAttempts = 0;
            user.LastLogin = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Login Success",
                user.FullName,
                user.Email,
                Role = user.Role!.RoleName
            });
        }
    }
}