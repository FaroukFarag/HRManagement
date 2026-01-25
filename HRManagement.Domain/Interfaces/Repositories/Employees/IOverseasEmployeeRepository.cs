using HRManagement.Domain.Interfaces.Repositories.Abstraction;
using HRManagement.Domain.Models.Employees;

namespace HRManagement.Domain.Interfaces.Repositories.Employees;

public interface IOverseasEmployeeRepository : IBaseRepository<OverseasEmployee, int>
{
}
