using HRManagement.Application.Dtos.Abstraction;
using HRManagement.Domain.Enums.Employees;
using HRManagement.Domain.Models.Employees;

namespace HRManagement.Application.Dtos.Employees;

public class EmployeeDto : BaseModelDto<int>
{
    public ResidencyStatus ResidencyStatus { get; set; }
    public string NationalId { get; set; } = string.Empty;
    public string NationalIdPlaceOfIssue { get; set; } = string.Empty;
    public DateOnly NationalIdDateOfIssue { get; set; }
    public DateOnly NationalIdExpiryDate { get; set; }
    public string IqamaNumber { get; set; } = string.Empty;
    public string IqamaPlaceOfIssue { get; set; } = string.Empty;
    public DateOnly IqamaDateOfIssue { get; set; }
    public DateOnly IqamaExpiryDate { get; set; }

    public PersonalInfoDto PersonalInfo { get; set; } = default!;
    public EmploymentInfoDto EmploymentInfo { get; set; } = default!;
    public ContractInfoDto ContractInfo { get; set; } = default!;
    public SalaryInfoDto SalaryInfo { get; set; } = default!;
    public ResidencyInfoDto ResidencyInfo { get; set; } = default!;

    public ICollection<Allowance> Allowances { get; set; } = [];
    public ICollection<Insurance> Insurances { get; set; } = [];
}
