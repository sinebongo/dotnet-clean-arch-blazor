using System.Security.Cryptography;
using System.Text;
using CleanArch.Infrastructure.Data;
using CleanArch.Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CleanArch.Web.Controllers;

// Token-based auth for external clients (a paired Next.js site, a mobile app,
// etc). The Blazor Server UI in this project uses cookie auth instead — see
// Components/Pages/Account/Login.razor.
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenService _tokenService;
    private readonly ApplicationDbContext _db;
    private readonly IConfiguration _configuration;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        IJwtTokenService tokenService,
        ApplicationDbContext db,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _db = db;
        _configuration = configuration;
    }

    public record LoginRequest(string Email, string Password);
    public record RefreshRequest(string RefreshToken);
    public record TokenResponse(string AccessToken, DateTimeOffset ExpiresAt, string RefreshToken);

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password))
            return Unauthorized(new { message = "Invalid email or password." });

        var roles = await _userManager.GetRolesAsync(user);
        var (accessToken, expiresAt) = _tokenService.CreateAccessToken(user, roles);
        var refreshToken = await IssueRefreshTokenAsync(user.Id);

        return Ok(new TokenResponse(accessToken, expiresAt, refreshToken));
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenResponse>> Refresh(RefreshRequest request)
    {
        var hash = Hash(request.RefreshToken);
        var stored = await _db.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == hash);

        if (stored is null || !stored.IsActive)
            return Unauthorized(new { message = "Invalid or expired refresh token." });

        stored.RevokedAt = DateTimeOffset.UtcNow;

        var user = await _userManager.FindByIdAsync(stored.UserId.ToString());
        if (user is null)
            return Unauthorized();

        var roles = await _userManager.GetRolesAsync(user);
        var (accessToken, expiresAt) = _tokenService.CreateAccessToken(user, roles);
        var newRefreshToken = await IssueRefreshTokenAsync(user.Id);

        await _db.SaveChangesAsync(CancellationToken.None);

        return Ok(new TokenResponse(accessToken, expiresAt, newRefreshToken));
    }

    [HttpPost("logout")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public async Task<IActionResult> Logout(RefreshRequest request)
    {
        var hash = Hash(request.RefreshToken);
        var stored = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash);
        if (stored is not null)
        {
            stored.RevokedAt = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync(CancellationToken.None);
        }

        return NoContent();
    }

    private async Task<string> IssueRefreshTokenAsync(Guid userId)
    {
        var raw = _tokenService.CreateRefreshToken();
        var days = double.Parse(_configuration["Jwt:RefreshTokenDays"] ?? "14");

        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = userId,
            TokenHash = Hash(raw),
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(days),
        });
        await _db.SaveChangesAsync(CancellationToken.None);

        return raw;
    }

    private static string Hash(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToBase64String(bytes);
    }
}
