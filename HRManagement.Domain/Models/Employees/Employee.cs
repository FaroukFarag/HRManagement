using HRManagement.Domain.Enums.Employees;
using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Domain.Models.Employees;

public class Employee : BaseModel<int>
{
    public ResidencyStatus ResidencyStatus { get; set; }
    public PersonalInfo PersonalInfo { get; set; } = default!;
    public EmploymentInfo EmploymentInfo { get; set; } = default!;
    public ContractInfo ContractInfo { get; set; } = default!;
    public SalaryInfo SalaryInfo { get; set; } = default!;
    public ResidencyInfo ResidencyInfo { get; set; } = default!;

    public ICollection<Allowance> Allowances { get; set; } = [];
    public ICollection<Insurance> Insurances { get; set; } = [];
}
