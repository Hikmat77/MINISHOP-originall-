using Application.DTOs.Auth;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Services;

namespace WebAPI.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(AppDbContext db, TokenService tokenService) : ControllerBase
{
    private readonly AppDbContext _db = db;
    private readonly TokenService _tokenService = tokenService;
    private readonly PasswordHasher<AppUser> _hasher = new();

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(AuthRequest request)
    {
        var username = request.Username.Trim();
        if (await _db.AppUsers.AnyAsync(user => user.Username == username))
        {
            return Conflict(new { message = "User already exists." });
        }

        var user = new AppUser { Username = username };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);
        _db.AppUsers.Add(user);
        await _db.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created, new { message = "Registered successfully." });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        var username = request.Username.Trim();
        var user = await _db.AppUsers.FirstOrDefaultAsync(candidate => candidate.Username == username);
        if (user is null ||
            _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) ==
            PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { message = "Wrong username or password." });
        }

        return Ok(new AuthResponse { Token = _tokenService.CreateToken(user) });
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new { message = "Logged out. Delete the token on the client." });
    }
}
