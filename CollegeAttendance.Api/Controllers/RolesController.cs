using AutoMapper;
using CollegeAttendance.Api.Application.Details;
using CollegeAttendance.Api.Domain.Entities;
using CollegeAttendance.Api.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeAttendance.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class RolesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public RolesController(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    [HttpGet]
    public ActionResult<List<RoleDto>> GetAll()
    {
        var roles = _db.Roles.OrderBy(r => r.RoleId).ToList();
        return Ok(_mapper.Map<List<RoleDto>>(roles));
    }

    [HttpPost]
    public ActionResult<RoleDto> Create(RoleDto dto)
    {
        if (_db.Roles.Any(r => r.RoleName == dto.RoleName))
            return Conflict(new { message = "Role already exists" });

        var role = _mapper.Map<Role>(dto);
        role.RoleId = 0;
        _db.Roles.Add(role);
        _db.SaveChanges();

        return Ok(_mapper.Map<RoleDto>(role));
    }
}