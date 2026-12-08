using System.ComponentModel.DataAnnotations;

namespace CollegeAttendance.Api.Application.Details;

public class CreateUserDto
{
    [Required, StringLength(100)] public string UserName { get; set; } = string.Empty;
    [Required, MinLength(6)] public string Password { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public int RoleId { get; set; }

    [Required, StringLength(150)] public string FullName { get; set; } = string.Empty;
    public DateTime? DOB { get; set; }
    public string? Gender { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? Department { get; set; }
    public int? Year { get; set; }
}