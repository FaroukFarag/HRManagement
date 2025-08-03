using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Domain.Models.Employees;

public class Allowance : BaseModel<int>
{
    public string AllowanceType { get; set; } = default!;
    public decimal Amount { get; set; }
    public bool PayrollIncluded { get; set; }
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = default!;
}
