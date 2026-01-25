using HRManagement.Application.Dtos.Employees;
using HRManagement.Application.Interfaces.Abstraction;
using HRManagement.Domain.Models.Employees;

namespace HRManagement.Application.Interfaces.Employees;

public interface IEmployeeService : IBaseService<CreateEmployeeDto, EmployeeDto,
    EmployeeDto, EmployeeDto, Employee, int>
{
}
