namespace CollegeAttendance.Api.Application.Details;

public class UserListDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Gender { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string? Contact { get; set; }
}