using HRManagement.Domain.Interfaces.Repositories.Roles;
using HRManagement.Domain.Interfaces.Specifications.Absraction;
using HRManagement.Domain.Models.Roles;
using HRManagement.Infrastructure.Data.Context;
using HRManagement.Infrastructure.Data.Repositories.Abstraction;

namespace HRManagement.Infrastructure.Data.Repositories.Roles;

public class RoleRepository(
HRManagementDbContext context,
    ISpecificationCombiner<Role> specificationCombiner) :
    BaseRepository<Role, int>(context, specificationCombiner), IRoleRepository
{
}
