using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Domain.Models.Employees;

public class ResidencyInfo : BaseModel<int>
{
    public string City { get; set; } = string.Empty;
    public string Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; }
    public string PostalCode { get; set; } = string.Empty;
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = default!;
}
