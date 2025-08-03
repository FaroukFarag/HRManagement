using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Domain.Models.Employees;

public class Insurance : BaseModel<int>
{
    public string InsuranceType { get; set; } = default!;
    public string RegistrationStatus { get; set; } = default!;
    public DateOnly EffectiveDate { get; set; }
    public string InsuranceProvider { get; set; } = default!;
    public string PolicyNumber { get; set; } = default!;
    public decimal Cost { get; set; }
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = default!;
}
