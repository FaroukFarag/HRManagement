using AutoMapper;
using HRManagement.Application.Dtos.Roles;
using HRManagement.Domain.Models.Roles;

namespace HRManagement.Application.AutoMapper.Roles;

public class RoleProfile : Profile
{
    public RoleProfile()
    {
        CreateMap<Role, RoleDto>().ReverseMap();
    }
}
