using HRManagement.Application.Dtos.Roles;
using HRManagement.Application.Interfaces.Roles;
using HRManagement.Domain.Models.Roles;
using HRManagement.WebApi.Controllers.Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.WebApi.Controllers.Roles;

[Route("api/[controller]")]
[ApiController]
public class RolesController(IRoleService service) :
    BaseController<IRoleService, RoleDto, RoleDto, RoleDto, RoleDto, Role,
        int>(service)
{
}

