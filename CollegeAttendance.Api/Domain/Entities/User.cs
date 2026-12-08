using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeAttendance.Api.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Role Role { get; set; } = null!;                 // many-to-one
    public UserDetails? UserDetails { get; set; }           // one-to-one

    [InverseProperty("User")]
    public ICollection<Attendance> AttendanceRecords { get; set; } = new List<Attendance>();     // one-to-many

    [InverseProperty("Recorder")]
    public ICollection<Attendance> RecordedAttendance { get; set; } = new List<Attendance>();    // one-to-many
}