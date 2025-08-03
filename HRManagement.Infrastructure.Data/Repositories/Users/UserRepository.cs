using HRManagement.Domain.Interfaces.Repositories.Users;
using HRManagement.Domain.Interfaces.Specifications.Absraction;
using HRManagement.Domain.Models.Users;
using HRManagement.Infrastructure.Data.Context;
using HRManagement.Infrastructure.Data.Repositories.Abstraction;

namespace HRManagement.Infrastructure.Data.Repositories.Users;
public class UserRepository(
HRManagementDbContext context,
    ISpecificationCombiner<User> specificationCombiner) :
    BaseRepository<User, int>(context, specificationCombiner), IUserRepository
{
}
