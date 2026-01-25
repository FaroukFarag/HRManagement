namespace HRManagement.Application.Dtos.Employees;

public class AllowanceDto
{
    public string AllowanceType { get; set; } = default!;
    public decimal Amount { get; set; }
    public bool PayrollIncluded { get; set; }
    public int EmployeeId { get; set; }
}
