namespace HRManagement.Application.Dtos.Employees;

public class SalaryInfoDto
{
    public decimal BaseSalary { get; set; }
    public string PayrollName { get; set; } = string.Empty;
    public DateOnly SalaryPaymentDate { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal Commission { get; set; }
    public int EmployeeId { get; set; }
}
