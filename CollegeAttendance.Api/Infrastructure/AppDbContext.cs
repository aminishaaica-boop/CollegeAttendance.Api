using CollegeAttendance.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CollegeAttendance.Api.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserDetails> UserDetails { get; set; }
    public DbSet<Attendance> Attendances { get; set; }
}