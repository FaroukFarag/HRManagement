using HRManagement.Domain.Interfaces.Repositories.Abstraction;
using HRManagement.Domain.Models.Users;

namespace HRManagement.Domain.Interfaces.Repositories.Users;

public interface IUserRepository : IBaseRepository<User, int>
{
}
