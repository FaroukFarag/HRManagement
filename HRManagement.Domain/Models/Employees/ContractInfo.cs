using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Domain.Models.Employees;

public class ContractInfo : BaseModel<int>
{
    public string ContractType { get; set; } = string.Empty;
    public DateOnly ContractIssueDate { get; set; }
    public DateOnly ContractEndDate { get; set; }
    public string ContractReminder { get; set; } = string.Empty;
    public string ProbationPeriod { get; set; } = string.Empty;
    public string PerformanceReview { get; set; } = string.Empty;
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = default!;
}
