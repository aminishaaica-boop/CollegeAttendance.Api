
using System.Security.Claims;
using AutoMapper;
using CollegeAttendance.Api.Application.Details;
using CollegeAttendance.Api.Domain.Entities;
using CollegeAttendance.Api.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollegeAttendance.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public UsersController(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // Admin: all users
    // Faculty: students only
    [HttpGet]
    [Authorize(Roles = "Admin,Faculty")]
    public ActionResult<List<UserListDto>> GetAll([FromQuery] int? roleId)
    {
        var query = _db.Users
            .Include(u => u.Role)
            .Include(u => u.UserDetails)
            .AsQueryable();

        if (User.IsInRole("Faculty"))
        {
            query = query.Where(u => u.Role.RoleName == "Student");
        }
        else if (roleId.HasValue)
        {
            query = query.Where(u => u.RoleId == roleId.Value);
        }

        var users = query.OrderBy(u => u.Id).ToList();

        return Ok(_mapper.Map<List<UserListDto>>(users));
    }

    // Admin: anyone
    // Faculty: students
    // Student: only themselves
    [HttpGet("{id}")]
    public ActionResult<UserDetailDto> GetById(int id)
    {
        var user = _db.Users
            .Include(u => u.Role)
            .Include(u => u.UserDetails)
            .FirstOrDefault(u => u.Id == id);

        if (user == null)
            return NotFound(new { message = "User not found" });

        if (User.IsInRole("Student") && user.Id != CurrentUserId)
            return Forbid();

        if (User.IsInRole("Faculty") && user.Role.RoleName != "Student")
            return Forbid();

        return Ok(_mapper.Map<UserDetailDto>(user));
    }

    // Create User - Admin only
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public ActionResult<UserDetailDto> Create(CreateUserDto dto)
    {
        if (!_db.Roles.Any(r => r.RoleId == dto.RoleId))
            return BadRequest(new { message = "Invalid role" });

        if (_db.Users.Any(u => u.UserName == dto.UserName))
            return Conflict(new { message = "User name already exists" });

        if (_db.Users.Any(u => u.Email == dto.Email))
            return Conflict(new { message = "Email already exists" });

        var user = _mapper.Map<User>(dto);

        // Hash password using BCrypt.Net-Next
        user.PasswordHash =
            global::BCrypt.Net.BCrypt.HashPassword(dto.Password);

        _db.Users.Add(user);

        _db.SaveChanges();

        var saved = _db.Users
            .Include(u => u.Role)
            .Include(u => u.UserDetails)
            .First(u => u.Id == user.Id);

        return CreatedAtAction(
            nameof(GetById),
            new { id = user.Id },
            _mapper.Map<UserDetailDto>(saved));
    }

    // Update User - Admin only
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Update(int id, UpdateUserDto dto)
    {
        var user = _db.Users
            .Include(u => u.UserDetails)
            .FirstOrDefault(u => u.Id == id);

        if (user == null)
            return NotFound(new { message = "User not found" });

        if (!_db.Roles.Any(r => r.RoleId == dto.RoleId))
            return BadRequest(new { message = "Invalid role" });

        if (_db.Users.Any(u => u.Id != id && u.UserName == dto.UserName))
            return Conflict(new { message = "User name already exists" });

        if (_db.Users.Any(u => u.Id != id && u.Email == dto.Email))
            return Conflict(new { message = "Email already exists" });

        _mapper.Map(dto, user);

        if (user.UserDetails == null)
        {
            user.UserDetails = _mapper.Map<UserDetails>(dto);
        }
        else
        {
            _mapper.Map(dto, user.UserDetails);
        }

        _db.SaveChanges();

        return NoContent();
    }

    // Delete User - Admin only
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        if (id == CurrentUserId)
            return BadRequest(new { message = "You cannot delete your own account" });

        var user = _db.Users.FirstOrDefault(u => u.Id == id);

        if (user == null)
            return NotFound(new { message = "User not found" });

        if (_db.Attendances.Any(a => a.UserId == id || a.RecordedBy == id))
        {
            return Conflict(new
            {
                message = "User has attendance records and cannot be deleted"
            });
        }

        _db.Users.Remove(user);

        _db.SaveChanges();

        return NoContent();
    }
}
