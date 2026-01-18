using HRManagement.Domain.Interfaces.Repositories.Abstraction;
using HRManagement.Domain.Models.Requests;

namespace HRManagement.Domain.Interfaces.Repositories.Requests;

public interface IRequestRepository : IBaseRepository<Request, int>
{
}
