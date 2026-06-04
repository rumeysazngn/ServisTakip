using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServisTakip.Application.Interfaces;

namespace ServisTakip.Api.Controllers;

[Authorize(Roles = "Admin,ServisDanismani")]
[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepository;

    public UsersController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userRepository.GetAllAsync();
        return Ok(users);
    }

    [HttpGet("technicians")]
    public async Task<IActionResult> GetTechnicians()
    {
        var users = await _userRepository.GetByRoleNameAsync("Teknisyen");
        return Ok(users);
    }

    [HttpGet("by-role/{roleName}")]
    public async Task<IActionResult> GetByRoleName(string roleName)
    {
        var users = await _userRepository.GetByRoleNameAsync(roleName);
        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
            return NotFound();

        return Ok(user);
    }
}