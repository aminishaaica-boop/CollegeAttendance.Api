using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeAttendance.Api.Domain.Entities;

public class Attendance
{
    public int AttendanceId { get; set; }
    public int UserId { get; set; }                 // student
    public DateOnly Date { get; set; }
    public string Status { get; set; } = "Present";
    public string Course { get; set; } = string.Empty;
    public int? RecordedBy { get; set; }            // faculty / admin

    [ForeignKey("UserId")]
    [InverseProperty("AttendanceRecords")]
    public User User { get; set; } = null!;

    [ForeignKey("RecordedBy")]
    [InverseProperty("RecordedAttendance")]
    public User? Recorder { get; set; }
}