using AutoMapper;
using CollegeAttendance.Api.Application.Details;
using CollegeAttendance.Api.Domain.Entities;

namespace CollegeAttendance.Api.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Role
        CreateMap<Role, RoleDto>().ReverseMap();

        // UserDetails
        CreateMap<UserDetails, UserDetailsDto>();

        // User -> dashboard row
        CreateMap<User, UserListDto>()
            .ForMember(d => d.RoleName, o => o.MapFrom(s => s.Role.RoleName))
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.UserDetails != null ? s.UserDetails.Gender : null))
            .ForMember(d => d.Contact, o => o.MapFrom(s => s.UserDetails != null ? s.UserDetails.PhoneNumber : null));

        // User -> view popup
        CreateMap<User, UserDetailDto>()
            .ForMember(d => d.RoleName, o => o.MapFrom(s => s.Role.RoleName));

        // Create: one DTO builds User + UserDetails (one-to-one)
        CreateMap<CreateUserDto, UserDetails>();
        CreateMap<CreateUserDto, User>()
            .ForMember(d => d.PasswordHash, o => o.Ignore())
            .ForMember(d => d.UserDetails, o => o.MapFrom(s => s));

        // Update
        CreateMap<UpdateUserDto, UserDetails>();
        CreateMap<UpdateUserDto, User>()
            .ForMember(d => d.UserDetails, o => o.Ignore());

        // Attendance
        CreateMap<Attendance, AttendanceDto>()
            .ForMember(d => d.StudentName, o => o.MapFrom(s =>
                s.User.UserDetails != null ? s.User.UserDetails.FullName : s.User.UserName))
            .ForMember(d => d.RecordedByName, o => o.MapFrom(s =>
                s.Recorder != null ? s.Recorder.UserName : string.Empty));

        CreateMap<CreateAttendanceDto, Attendance>();
    }
}