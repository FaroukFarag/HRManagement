using HRManagement.Domain.Enums.Employees;
using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Domain.Models.Employees;

public class Employee : BaseModel<int>
{
    public string NameEn { get; set; } = default!;
    public string NameAr { get; set; } = default!;
    public string EmployeeId { get; set; } = default!;
    public Gender Gender { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public MaritalStatus MaritalStatus { get; set; }
    public Religion Religion { get; set; }
    public string Nationality { get; set; } = default!;
    public string BusinessEmail { get; set; } = default!;
    public string PersonalEmail { get; set; } = default!;
    public string MobileNumber { get; set; } = default!;
    public string? PhoneNumber { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactRelationship { get; set; }
    public string? EmergencyContactMobileNumber { get; set; }
    public ResidencyStatus ResidencyStatus { get; set; }
    public EmployeeResidencyDetails ResidencyDetails { get; set; } = default!;
    public string JobTitle { get; set; } = default!;
    public string Department { get; set; } = default!;
    public string EmploymentType { get; set; } = default!;
    public string CompanyLocation { get; set; } = default!;
    public DateOnly JoiningDate { get; set; } = default!;
    public string Grade { get; set; } = default!;
    public string DirectorManager { get; set; } = default!;
    public string BusinessUnit { get; set; } = default!;
    public string Group { get; set; } = default!;
    public string ContractType { get; set; } = default!;
    public DateOnly ContractIssueDate { get; set; } = default!;
    public DateOnly ContractEndDate { get; set; } = default!;
    public string ContractReminder { get; set; } = default!;
    public string ProbationPeriod { get; set; } = default!;
    public string PerformanceReview { get; set; } = default!;
    public decimal BaseSalary { get; set; }
    public string PayrollName { get; set; } = default!;
    public DateOnly SalaryPaymentDate { get; set; }
    public string PaymentMethod { get; set; } = default!;
    public decimal Commission { get; set; }

    public IEnumerable<Allowance> Allowances { get; set; } = default!;
    public IEnumerable<Insurance> Insurances { get; set; } = default!;
}
