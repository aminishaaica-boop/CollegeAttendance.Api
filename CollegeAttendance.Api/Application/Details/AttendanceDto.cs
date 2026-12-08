namespace CollegeAttendance.Api.Application.Details;

public class AttendanceDto
{
    public int AttendanceId { get; set; }
    public int UserId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Course { get; set; } = string.Empty;
    public int? RecordedBy { get; set; }
    public string RecordedByName { get; set; } = string.Empty;
}