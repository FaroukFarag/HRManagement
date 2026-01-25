using HRManagement.Application.Dtos.Employees;
using HRManagement.Domain.Models.Employees;

namespace HRManagement.Application.Factories.Interfaces.Employees;

public interface IEmployeeFactory
{
    Employee CreateEmployee(CreateEmployeeDto dto);
    dynamic CreateResidencySpecificDataAsync(CreateEmployeeDto dto, Employee employee);
}
