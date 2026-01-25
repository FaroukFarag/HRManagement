using AutoMapper;
using HRManagement.Application.Dtos.Employees;
using HRManagement.Application.Factories.Interfaces.Employees;
using HRManagement.Domain.Enums.Employees;
using HRManagement.Domain.Models.Employees;

namespace HRManagement.Application.Factories.Implementations.Employees;

public class EmployeeFactory(IMapper mapper) : IEmployeeFactory
{
    private readonly IMapper _mapper = mapper;

    public Employee CreateEmployee(CreateEmployeeDto dto)
    {
        var employee = new Employee
        {
            ResidencyStatus = dto.ResidencyStatus,
            PersonalInfo = CreatePersonalInfo(dto.PersonalInfo),
            EmploymentInfo = CreateEmploymentInfo(dto.EmploymentInfo),
            ContractInfo = CreateContractInfo(dto.ContractInfo),
            SalaryInfo = CreateSalaryInfo(dto.SalaryInfo),
            ResidencyInfo = CreateResidencyInfo(dto.ResidencyInfo)
        };

        employee.PersonalInfo.Employee = employee;
        employee.EmploymentInfo.Employee = employee;
        employee.ContractInfo.Employee = employee;
        employee.SalaryInfo.Employee = employee;
        employee.ResidencyInfo.Employee = employee;

        return employee;
    }

    public dynamic CreateResidencySpecificDataAsync(CreateEmployeeDto dto, Employee employee)
    {
        return dto.ResidencyStatus switch
        {
            ResidencyStatus.Citizen => CreateCitizenEmployee(dto, employee),
            ResidencyStatus.Resident => CreateResidentEmployee(dto, employee),
            ResidencyStatus.OverSeasEmployee => CreateOverseasEmployee(dto, employee),
            _ => throw new InvalidOperationException($"Unsupported residency status: {dto.ResidencyStatus}")
        };
    }

    private CitizenEmployee CreateCitizenEmployee(CreateEmployeeDto dto, Employee employee)
    {
        return new CitizenEmployee
        {
            NationalId = dto.NationalId ?? throw new ArgumentException("National ID is required for citizens"),
            NationalIdPlaceOfIssue = dto.NationalIdPlaceOfIssue ?? string.Empty,
            NationalIdDateOfIssue = dto.NationalIdDateOfIssue ?? DateOnly.MinValue,
            NationalIdExpiryDate = dto.NationalIdExpiryDate ?? DateOnly.MinValue,
            Employee = employee
        };
    }

    private ResidentEmployee CreateResidentEmployee(CreateEmployeeDto dto, Employee employee)
    {
        return new ResidentEmployee
        {
            IqamaNumber = dto.IqamaNumber ?? throw new ArgumentException("Iqama number is required for residents"),
            IqamaPlaceOfIssue = dto.IqamaPlaceOfIssue ?? string.Empty,
            IqamaDateOfIssue = dto.IqamaDateOfIssue ?? DateOnly.MinValue,
            IqamaExpiryDate = dto.IqamaExpiryDate ?? DateOnly.MinValue,
            Employee = employee
        };
    }

    private OverseasEmployee CreateOverseasEmployee(CreateEmployeeDto dto, Employee employee)
    {
        return new OverseasEmployee
        {
            IqamaNumber = dto.IqamaNumber,
            IqamaPlaceOfIssue = dto.IqamaPlaceOfIssue,
            IqamaDateOfIssue = dto.IqamaDateOfIssue ?? DateOnly.MinValue,
            IqamaExpiryDate = dto.IqamaExpiryDate ?? DateOnly.MinValue,
            Employee = employee
        };
    }

    private PersonalInfo CreatePersonalInfo(PersonalInfoDto dto)
    {
        return new PersonalInfo
        {
            NameEn = dto.NameEn,
            NameAr = dto.NameAr,
            Gender = dto.Gender,
            DateOfBirth = dto.DateOfBirth,
            MaritalStatus = dto.MaritalStatus,
            Religion = dto.Religion,
            Nationality = dto.Nationality,
            BusinessEmail = dto.BusinessEmail,
            PersonalEmail = dto.PersonalEmail,
            MobileNumber = dto.MobileNumber,
            PhoneNumber = dto.PhoneNumber,
            EmergencyContactName = dto.EmergencyContactName,
            EmergencyContactRelationship = dto.EmergencyContactRelationship,
            EmergencyContactMobileNumber = dto.EmergencyContactMobileNumber
        };
    }

    private EmploymentInfo CreateEmploymentInfo(EmploymentInfoDto dto) =>
        new()
        {
            JobTitle = dto.JobTitle,
            Department = dto.Department,
            EmploymentType = dto.EmploymentType,
            CompanyLocation = dto.CompanyLocation,
            JoiningDate = dto.JoiningDate,
            Grade = dto.Grade,
            DirectorManager = dto.DirectorManager,
            BusinessUnit = dto.BusinessUnit,
            Group = dto.Group,
            EmployeeId = dto.EmployeeId
        };

    private ContractInfo CreateContractInfo(ContractInfoDto dto) => new()
    {
        ContractType = dto.ContractType,
        ContractIssueDate = dto.ContractIssueDate,
        ContractEndDate = dto.ContractEndDate,
        ContractReminder = dto.ContractReminder,
        ProbationPeriod = dto.ProbationPeriod,
        PerformanceReview = dto.PerformanceReview
    };

    private SalaryInfo CreateSalaryInfo(SalaryInfoDto dto) => new()
    {
        BaseSalary = dto.BaseSalary,
        PayrollName = dto.PayrollName,
        SalaryPaymentDate = dto.SalaryPaymentDate,
        PaymentMethod = dto.PaymentMethod,
        Commission = dto.Commission,
        EmployeeId = dto.EmployeeId
    };

    private ResidencyInfo CreateResidencyInfo(ResidencyInfoDto dto) => new()
    {
        City = dto.City,
        Address1 = dto.Address1,
        Address2 = dto.Address2,
        PostalCode = dto.PostalCode,
        EmployeeId = dto.EmployeeId
    };
}
