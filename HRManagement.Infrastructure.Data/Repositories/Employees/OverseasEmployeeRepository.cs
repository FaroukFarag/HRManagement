using HRManagement.Domain.Interfaces.Repositories.Employees;
using HRManagement.Domain.Interfaces.Specifications.Absraction;
using HRManagement.Domain.Models.Employees;
using HRManagement.Infrastructure.Data.Context;
using HRManagement.Infrastructure.Data.Repositories.Abstraction;

namespace HRManagement.Infrastructure.Data.Repositories.Employees;

public class OverseasEmployeeRepository(
    HRManagementDbContext context,
    ISpecificationCombiner<OverseasEmployee> specificationCombiner) :
    BaseRepository<OverseasEmployee, int>(context, specificationCombiner),
    IOverseasEmployeeRepository
{
}
