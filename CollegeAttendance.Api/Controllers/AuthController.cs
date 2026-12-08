using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using CollegeAttendance.Api.Application.Details;
using CollegeAttendance.Api.Domain.Entities;
using CollegeAttendance.Api.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace CollegeAttendance.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IConfiguration _config;

    public AuthController(AppDbContext db, IMapper mapper, IConfiguration config)
    {
        _db = db;
        _mapper = mapper;
        _config = config;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public ActionResult<LoginResponseDto> Login(LoginDto dto)
    {
        var user = _db.Users
            .Include(u => u.Role)
            .Include(u => u.UserDetails)
            .FirstOrDefault(u => u.UserName == dto.UserName);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Unauthorized(new { message = "Invalid user name or password" });

        return Ok(new LoginResponseDto
        {
            Token = CreateToken(user),
            UserId = user.Id,
            UserName = user.UserName,
            FullName = user.UserDetails != null ? user.UserDetails.FullName : user.UserName,
            Role = user.Role.RoleName
        });
    }

    // One-time use: creates the 3 roles and the first Admin when the Users table is empty
    [AllowAnonymous]
    [HttpPost("setup-admin")]
    public IActionResult SetupAdmin(CreateUserDto dto)
    {
        if (_db.Users.Any())
            return BadRequest(new { message = "Setup already done" });

        if (!_db.Roles.Any())
        {
            _db.Roles.AddRange(
                new Role { RoleName = "Admin", Description = "System administrator" },
                new Role { RoleName = "Faculty", Description = "Teaching staff" },
                new Role { RoleName = "Student", Description = "Enrolled student" }
            );
            _db.SaveChanges();
        }

        var adminRole = _db.Roles.First(r => r.RoleName == "Admin");
        dto.RoleId = adminRole.RoleId;

        var user = _mapper.Map<User>(dto);
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        _db.Users.Add(user);
        _db.SaveChanges();

        return Ok(new { message = "Admin created. Now login." });
    }

    private string CreateToken(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, user.Role.RoleName)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}