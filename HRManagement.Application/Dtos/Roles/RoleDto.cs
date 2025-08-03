using HRManagement.Application.Dtos.Abstraction;

namespace HRManagement.Application.Dtos.Roles;

public class RoleDto : BaseModelDto<int>
{
    public string Name { get; set; } = default!;
}
