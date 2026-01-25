using HRManagement.Domain.Enums.Employees;

namespace HRManagement.Application.Dtos.Employees;

public class CreateEmployeeDto
{
    public ResidencyStatus ResidencyStatus { get; set; }
    public PersonalInfoDto PersonalInfo { get; set; } = default!;
    public EmploymentInfoDto EmploymentInfo { get; set; } = default!;
    public ContractInfoDto ContractInfo { get; set; } = default!;
    public SalaryInfoDto SalaryInfo { get; set; } = default!;
    public ResidencyInfoDto ResidencyInfo { get; set; } = default!;

    public string? NationalId { get; set; }
    public string? IqamaNumber { get; set; }
    public string? NationalIdPlaceOfIssue { get; set; }
    public string? IqamaPlaceOfIssue { get; set; }
    public DateOnly? NationalIdDateOfIssue { get; set; }
    public DateOnly? IqamaDateOfIssue { get; set; }
    public DateOnly? NationalIdExpiryDate { get; set; }
    public DateOnly? IqamaExpiryDate { get; set; }

    public string? HomeNationality { get; set; }
    public string? PassportNumber { get; set; }
    public string? PassportPlaceOfIssue { get; set; }
    public DateOnly? PassportDateOfIssue { get; set; }
    public DateOnly? PassportExpiryDate { get; set; }
    public string? HomeCity { get; set; }
    public string? HomeAddress1 { get; set; }
    public string? HomeAddress2 { get; set; }
}
