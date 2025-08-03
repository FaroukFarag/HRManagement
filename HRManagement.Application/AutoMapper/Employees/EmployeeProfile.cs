using AutoMapper;
using HRManagement.Application.Dtos.Employees;
using HRManagement.Domain.Models.Employees;

namespace HRManagement.Application.AutoMapper.Employees;

public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        CreateMap<Employee, EmployeeDto>().ReverseMap();
    }
}
