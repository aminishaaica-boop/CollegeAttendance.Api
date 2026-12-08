using System.ComponentModel.DataAnnotations;

namespace CollegeAttendance.Api.Application.Details;

public class RoleDto
{
    public int RoleId { get; set; }
    [Required, StringLength(50)] public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
}