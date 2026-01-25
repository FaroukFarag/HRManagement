using HRManagement.Application.Dtos.Employees;
using HRManagement.Application.Interfaces.Employees;
using HRManagement.Domain.Models.Employees;
using HRManagement.WebApi.Controllers.Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.WebApi.Controllers.Employees;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController(IEmployeeService service) :
    BaseController<IEmployeeService, CreateEmployeeDto, EmployeeDto, EmployeeDto,
        EmployeeDto, Employee, int>(service)
{
}
