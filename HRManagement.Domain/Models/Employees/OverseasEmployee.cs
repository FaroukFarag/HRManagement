using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Domain.Models.Employees;

public class OverseasEmployee : BaseModel<int>
{
    public string? IqamaNumber { get; set; }
    public string? IqamaPlaceOfIssue { get; set; }
    public DateOnly IqamaDateOfIssue { get; set; }
    public DateOnly IqamaExpiryDate { get; set; }
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = null!;
}
