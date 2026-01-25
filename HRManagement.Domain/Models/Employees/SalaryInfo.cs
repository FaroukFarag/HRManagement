using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Domain.Models.Employees;

public class SalaryInfo : BaseModel<int>
{
    public decimal BaseSalary { get; set; }
    public string PayrollName { get; set; } = string.Empty;
    public DateOnly SalaryPaymentDate { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal Commission { get; set; }
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = default!;
}
