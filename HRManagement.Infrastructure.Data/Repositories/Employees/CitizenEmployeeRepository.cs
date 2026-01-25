using HRManagement.Domain.Interfaces.Repositories.Employees;
using HRManagement.Domain.Interfaces.Specifications.Absraction;
using HRManagement.Domain.Models.Employees;
using HRManagement.Infrastructure.Data.Context;
using HRManagement.Infrastructure.Data.Repositories.Abstraction;

namespace HRManagement.Infrastructure.Data.Repositories.Employees;

public class CitizenEmployeeRepository(
    HRManagementDbContext context,
    ISpecificationCombiner<CitizenEmployee> specificationCombiner) :
    BaseRepository<CitizenEmployee, int>(context, specificationCombiner),
    ICitizenEmployeeRepository
{
}
