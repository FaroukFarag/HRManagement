using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Domain.Models.Employees;

public class CitizenEmployee : BaseModel<int>
{
    public string NationalId { get; set; } = string.Empty;
    public string NationalIdPlaceOfIssue { get; set; } = string.Empty;
    public DateOnly NationalIdDateOfIssue { get; set; }
    public DateOnly NationalIdExpiryDate { get; set; }
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = default!;
}
