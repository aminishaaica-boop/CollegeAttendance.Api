namespace CollegeAttendance.Api.Application.Details;

public class UserDetailDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public UserDetailsDto? UserDetails { get; set; }
}