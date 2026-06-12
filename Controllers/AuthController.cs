using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SchoolApi.DTOs;

namespace SchoolApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _config;

    public AuthController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration config)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _config = config;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        if (await _userManager.FindByEmailAsync(dto.Email) != null)
            return BadRequest(new { error = "Email already registered" });

        var user = new IdentityUser { UserName = dto.Email, Email = dto.Email };
        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        var role = dto.Role ?? "Student";
        if (!await _roleManager.RoleExistsAsync(role))
            await _roleManager.CreateAsync(new IdentityRole(role));
        await _userManager.AddToRoleAsync(user, role);

        await _userManager.AddClaimAsync(user, new Claim("FirstName", dto.FirstName));
        await _userManager.AddClaimAsync(user, new Claim("LastName", dto.LastName));

        return Ok(await GenerateResponse(user, dto.FirstName, dto.LastName, role));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return Unauthorized(new { error = "Invalid email or password" });

        var roles = await _userManager.GetRolesAsync(user);
        var claims = await _userManager.GetClaimsAsync(user);
        var firstName = claims.FirstOrDefault(c => c.Type == "FirstName")?.Value ?? "";
        var lastName = claims.FirstOrDefault(c => c.Type == "LastName")?.Value ?? "";
        var role = roles.FirstOrDefault() ?? "Student";

        return Ok(await GenerateResponse(user, firstName, lastName, role));
    }

    [Authorize]
    [HttpGet("profile")]
    public async Task<ActionResult<AuthResponseDto>> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();
        var roles = await _userManager.GetRolesAsync(user);
        var claims = await _userManager.GetClaimsAsync(user);
        return Ok(await GenerateResponse(user,
            claims.FirstOrDefault(c => c.Type == "FirstName")?.Value ?? "",
            claims.FirstOrDefault(c => c.Type == "LastName")?.Value ?? "",
            roles.FirstOrDefault() ?? ""));
    }

    private Task<AuthResponseDto> GenerateResponse(IdentityUser user, string firstName, string lastName, string role)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!),
            new(ClaimTypes.Role, role),
            new("FirstName", firstName),
            new("LastName", lastName)
        };
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds);
        return Task.FromResult(new AuthResponseDto(new JwtSecurityTokenHandler().WriteToken(token), user.Email!, role, firstName, lastName));
    }
}
