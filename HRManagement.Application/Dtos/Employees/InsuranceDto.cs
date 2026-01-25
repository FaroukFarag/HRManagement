namespace HRManagement.Application.Dtos.Employees;

public class InsuranceDto
{
    public string InsuranceType { get; set; } = default!;
    public string RegistrationStatus { get; set; } = default!;
    public DateOnly EffectiveDate { get; set; }
    public string InsuranceProvider { get; set; } = default!;
    public string PolicyNumber { get; set; } = default!;
    public decimal Cost { get; set; }
    public int EmployeeId { get; set; }
}
