using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Domain.Models.Employees;

public class ResidentEmployee : BaseModel<int>
{
    public string IqamaNumber { get; set; } = string.Empty;
    public string IqamaPlaceOfIssue { get; set; } = string.Empty;
    public DateOnly IqamaDateOfIssue { get; set; }
    public DateOnly IqamaExpiryDate { get; set; }
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = default!;
}
