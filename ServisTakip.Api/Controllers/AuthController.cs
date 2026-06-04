using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServisTakip.Api.Helpers;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Dtos;
using System.Security.Claims;

namespace ServisTakip.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthRepository _authRepository;
    private readonly JwtTokenGenerator _jwtTokenGenerator;

    public AuthController(
        IAuthRepository authRepository,
        JwtTokenGenerator jwtTokenGenerator)
    {
        _authRepository = authRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("Email ve şifre zorunludur.");
        }

        var user = await _authRepository.GetByEmailAsync(request.Email);

        if (user is null)
            return Unauthorized("Email veya şifre hatalı.");

        var isPasswordValid = PasswordHasher.Verify(request.Password, user.PasswordHash);

        if (!isPasswordValid)
            return Unauthorized("Email veya şifre hatalı.");

        var response = _jwtTokenGenerator.GenerateToken(user);

        return Ok(response);
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var fullName = User.FindFirstValue(ClaimTypes.Name);
        var email = User.FindFirstValue(ClaimTypes.Email);
        var role = User.FindFirstValue(ClaimTypes.Role);
        var roleId = User.FindFirstValue("roleId");

        return Ok(new
        {
            userId,
            fullName,
            email,
            role,
            roleId
        });
    }
}