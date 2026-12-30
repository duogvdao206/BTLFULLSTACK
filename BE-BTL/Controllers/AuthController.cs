using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TraSua.Api.Auth;
using TraSua.Api.Data;
using TraSua.Api.Dtos;
using TraSua.Api.Entities;

namespace TraSua.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AppDbContext db, IConfiguration config) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Username == request.Username);
        if (user is null ||
            new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password)
                == PasswordVerificationResult.Failed)
        {
            return Problem("Sai tên đăng nhập hoặc mật khẩu.", statusCode: 401);
        }

        return SignIn(user);
    }

    /// <summary>Khách tự tạo tài khoản. Luôn là vai trò Customer, đăng ký xong được đăng nhập luôn.</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Register(RegisterRequest request)
    {
        var username = request.Username.Trim();
        if (await db.Users.AnyAsync(x => x.Username == username))
            return Problem("Tên đăng nhập này đã có người dùng.", statusCode: 409);

        var user = new User { Username = username, FullName = request.FullName.Trim(), Role = Roles.Customer };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, request.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync();

        return SignIn(user);
    }

    // tạo token cho người đã xác thực xong
    private LoginResponse SignIn(User user)
    {
        var expires = DateTime.UtcNow.AddHours(8);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Role, user.Role),
        };
        if (user.BranchId is not null) claims.Add(new("branchId", user.BranchId.Value.ToString()));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Issuer"],
            claims: claims,
            expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new LoginResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            expires,
            new UserDto(user.Id, user.Username, user.FullName, user.Role, user.BranchId));
    }
}
