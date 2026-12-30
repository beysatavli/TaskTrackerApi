using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TaskTracker.Api.Context;
using TaskTracker.Api.Dtos;
using TaskTracker.Api.Entities;

namespace TaskTracker.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(AuthDto dto)
    {
        var userExists = await _context.AppUsers.AnyAsync(x => x.Username.ToLower() == dto.Username.ToLower());
        if (userExists) return BadRequest("Bu kullanıcı adı zaten alınmış.");

        var user = new AppUser
        {
            Username = dto.Username,
            PasswordHash = HashPassword(dto.Password)
        };

        await _context.AppUsers.AddAsync(user);
        await _context.SaveChangesAsync();
        return Ok("Kayıt işlemi başarılı! Şimdi giriş yapabilirsiniz.");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthDto dto)
    {
        var user = await _context.AppUsers.FirstOrDefaultAsync(x => x.Username.ToLower() == dto.Username.ToLower());
        if (user == null || user.PasswordHash != HashPassword(dto.Password))
            return Unauthorized("Kullanıcı adı veya şifre hatalı.");

        var token = GenerateJwtToken(user);
        return Ok(new { Token = token, Username = user.Username });
    }

    private string GenerateJwtToken(AppUser user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username)
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpirationMinutes"]!)),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}
