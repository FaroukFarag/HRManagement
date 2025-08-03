using AutoMapper;
using HRManagement.Application.Dtos.Users;
using HRManagement.Domain.Models.Users;

namespace HRManagement.Application.AutoMapper.Users;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, UserDto>().ReverseMap();
    }
}
