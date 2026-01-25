namespace HRManagement.Application.Dtos.Employees;

public class ContractInfoDto
{
    public string ContractType { get; set; } = string.Empty;
    public DateOnly ContractIssueDate { get; set; }
    public DateOnly ContractEndDate { get; set; }
    public string ContractReminder { get; set; } = string.Empty;
    public string ProbationPeriod { get; set; } = string.Empty;
    public string PerformanceReview { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
}
