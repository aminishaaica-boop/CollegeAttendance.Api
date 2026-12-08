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
public class AttendanceController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public AttendanceController(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private IQueryable<Attendance> BaseQuery()
    {
        return _db.Attendances
            .Include(a => a.User).ThenInclude(u => u.UserDetails)
            .Include(a => a.User).ThenInclude(u => u.Role)
            .Include(a => a.Recorder);
    }

    // Admin: all   Faculty: students only   Student: own records only
    [HttpGet]
    public ActionResult<List<AttendanceDto>> GetAll([FromQuery] int? userId, [FromQuery] string? course)
    {
        var query = BaseQuery();

        if (User.IsInRole("Student"))
            query = query.Where(a => a.UserId == CurrentUserId);
        else if (User.IsInRole("Faculty"))
            query = query.Where(a => a.User.Role.RoleName == "Student");

        if (userId.HasValue && !User.IsInRole("Student"))
            query = query.Where(a => a.UserId == userId.Value);

        if (!string.IsNullOrWhiteSpace(course))
            query = query.Where(a => a.Course == course);

        var list = query.OrderByDescending(a => a.Date).ThenBy(a => a.UserId).ToList();
        return Ok(_mapper.Map<List<AttendanceDto>>(list));
    }

    [HttpGet("{id}")]
    public ActionResult<AttendanceDto> GetById(int id)
    {
        var item = BaseQuery().FirstOrDefault(a => a.AttendanceId == id);
        if (item == null) return NotFound(new { message = "Attendance not found" });

        if (User.IsInRole("Student") && item.UserId != CurrentUserId) return Forbid();
        if (User.IsInRole("Faculty") && item.User.Role.RoleName != "Student") return Forbid();

        return Ok(_mapper.Map<AttendanceDto>(item));
    }

    // Admin and Faculty can add (for students only)
    [HttpPost]
    [Authorize(Roles = "Admin,Faculty")]
    public ActionResult<AttendanceDto> Create(CreateAttendanceDto dto)
    {
        var student = _db.Users.Include(u => u.Role).FirstOrDefault(u => u.Id == dto.UserId);
        if (student == null || student.Role.RoleName != "Student")
            return BadRequest(new { message = "Attendance can only be recorded for a student" });

        if (_db.Attendances.Any(a => a.UserId == dto.UserId && a.Date == dto.Date && a.Course == dto.Course))
            return Conflict(new { message = "Attendance already recorded for this student, date and course" });

        var attendance = _mapper.Map<Attendance>(dto);
        attendance.RecordedBy = CurrentUserId;

        _db.Attendances.Add(attendance);
        _db.SaveChanges();

        var saved = BaseQuery().First(a => a.AttendanceId == attendance.AttendanceId);
        return CreatedAtAction(nameof(GetById), new { id = attendance.AttendanceId },
            _mapper.Map<AttendanceDto>(saved));
    }

    // Admin and Faculty can edit
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Faculty")]
    public IActionResult Update(int id, UpdateAttendanceDto dto)
    {
        var item = BaseQuery().FirstOrDefault(a => a.AttendanceId == id);
        if (item == null) return NotFound(new { message = "Attendance not found" });

        if (User.IsInRole("Faculty") && item.User.Role.RoleName != "Student") return Forbid();

        if (_db.Attendances.Any(a => a.AttendanceId != id && a.UserId == item.UserId
                                     && a.Date == dto.Date && a.Course == dto.Course))
            return Conflict(new { message = "Attendance already recorded for this student, date and course" });

        item.Date = dto.Date;
        item.Status = dto.Status;
        item.Course = dto.Course;
        item.RecordedBy = CurrentUserId;

        _db.SaveChanges();
        return NoContent();
    }

    // Admin only
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        var item = _db.Attendances.FirstOrDefault(a => a.AttendanceId == id);
        if (item == null) return NotFound(new { message = "Attendance not found" });

        _db.Attendances.Remove(item);
        _db.SaveChanges();
        return NoContent();
    }
}