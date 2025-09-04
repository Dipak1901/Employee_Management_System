using Employee_Management_System.Data;
using Employee_Management_System.Models;
using Employee_Management_System.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly AppDbContext _context;

        public AuthController(UserManager<AppUser> userManager, ITokenService tokenService, AppDbContext context)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _context = context;
        }

        // ---------------- REGISTER ----------------
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var existing = await _userManager.FindByEmailAsync(dto.Email);
            if (existing != null)
                return BadRequest("Email already in use.");

            var user = new AppUser { UserName = dto.Email, Email = dto.Email, EmailConfirmed = true };
            var res = await _userManager.CreateAsync(user, dto.Password);
            if (!res.Succeeded) return BadRequest(res.Errors);

            // Add default Employee role
            await _userManager.AddToRoleAsync(user, "Employee");

            // Link to existing employee if found by email
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Email == dto.Email);
            if (employee != null)
            {
                // only link if not yet linked
                if (string.IsNullOrEmpty(employee.AppUserId))
                {
                    employee.AppUserId = user.Id;
                    _context.Employees.Update(employee);
                    await _context.SaveChangesAsync();
                }
            }
            else
            {
                // Create minimal employee record for this user (optional)
                var newEmp = new Employee
                {
                    FirstName = dto.Email.Split('@')[0],
                    LastName = "",
                    Email = dto.Email,
                    Phone = string.Empty,
                    HireDate = DateTime.UtcNow,
                    Salary = 0,
                    IsActive = true,
                    AppUserId = user.Id
                };
                _context.Employees.Add(newEmp);
                await _context.SaveChangesAsync();
            }

            // Optionally return tokens (login after register)
            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = await _tokenService.GenerateAccessTokenAsync(user, roles);
            var refresh = _tokenService.GenerateRefreshToken();
            _context.RefreshTokens.Add(new RefreshToken { UserId = user.Id, Token = refresh.Token, ExpiresAt = refresh.ExpiresAt });
            await _context.SaveChangesAsync();

            return Ok(new { AccessToken = accessToken, RefreshToken = refresh.Token, ExpiresAt = refresh.ExpiresAt });
        }


        // ---------------- LOGIN ----------------
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                return Unauthorized("Invalid credentials.");

            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = await _tokenService.GenerateAccessTokenAsync(user, roles);
            var refresh = _tokenService.GenerateRefreshToken();

            var rt = new RefreshToken
            {
                UserId = user.Id,
                Token = refresh.Token,
                ExpiresAt = refresh.ExpiresAt
            };
            _context.RefreshTokens.Add(rt);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                AccessToken = accessToken,
                RefreshToken = refresh.Token,
                ExpiresAt = refresh.ExpiresAt
            });
        }

        // ---------------- REFRESH ----------------
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshDto dto)
        {
            var existing = await _context.RefreshTokens.FirstOrDefaultAsync(r => r.Token == dto.RefreshToken);
            if (existing == null || existing.Revoked || existing.ExpiresAt < DateTime.UtcNow)
                return Unauthorized("Invalid refresh token.");

            var user = await _userManager.FindByIdAsync(existing.UserId);
            if (user == null) return Unauthorized();

            // revoke old refresh token
            existing.Revoked = true;

            // issue new refresh token
            var newRefresh = _tokenService.GenerateRefreshToken();
            var rt = new RefreshToken
            {
                UserId = user.Id,
                Token = newRefresh.Token,
                ExpiresAt = newRefresh.ExpiresAt
            };
            _context.RefreshTokens.Add(rt);
            await _context.SaveChangesAsync();

            var roles = await _userManager.GetRolesAsync(user);
            var accessToken = await _tokenService.GenerateAccessTokenAsync(user, roles);

            return Ok(new
            {
                AccessToken = accessToken,
                RefreshToken = newRefresh.Token,
                ExpiresAt = newRefresh.ExpiresAt
            });
        }

        // ---------------- LOGOUT ----------------
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshDto dto)
        {
            var existing = await _context.RefreshTokens.FirstOrDefaultAsync(r => r.Token == dto.RefreshToken);
            if (existing == null) return NotFound();

            existing.Revoked = true;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    // DTOs
    public record RegisterDto(string Email, string Password);
    public record LoginDto(string Email, string Password);
    public record RefreshDto(string RefreshToken);
}
