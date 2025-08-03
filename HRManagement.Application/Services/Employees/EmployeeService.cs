using AutoMapper;
using HRManagement.Application.Dtos.Employees;
using HRManagement.Application.Interfaces.Employees;
using HRManagement.Application.Services.Abstraction;
using HRManagement.Domain.Interfaces.Repositories.Employees;
using HRManagement.Domain.Interfaces.UnitOfWork;
using HRManagement.Domain.Models.Employees;

namespace HRManagement.Application.Services.Employees;

public class EmployeeService(
    IEmployeeRepository repository,
    IUnitOfWork unitOfWork,
    IMapper mapper) :
    BaseService<Employee, EmployeeDto, int>(repository, unitOfWork, mapper),
    IEmployeeService
{
}
