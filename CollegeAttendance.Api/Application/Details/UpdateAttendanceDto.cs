using System.ComponentModel.DataAnnotations;

namespace CollegeAttendance.Api.Application.Details;

public class UpdateAttendanceDto
{
    [Required] public DateOnly Date { get; set; }

    [Required, RegularExpression("^(Present|Absent|Late)$", ErrorMessage = "Status must be Present, Absent or Late")]
    public string Status { get; set; } = string.Empty;

    [Required, StringLength(100)] public string Course { get; set; } = string.Empty;
}