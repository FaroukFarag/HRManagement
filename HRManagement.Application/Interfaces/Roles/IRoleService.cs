using HRManagement.Application.Dtos.Roles;
using HRManagement.Application.Interfaces.Abstraction;
using HRManagement.Domain.Models.Roles;

namespace HRManagement.Application.Interfaces.Roles;

public interface IRoleService : IBaseService<RoleDto, RoleDto, RoleDto, RoleDto,
    Role, int>
{
}
