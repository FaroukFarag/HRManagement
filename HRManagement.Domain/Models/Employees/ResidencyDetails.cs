using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Domain.Models.Employees;

public class ResidencyDetails : BaseModel<int>
{
    public string City { get; set; } = default!;
    public string Address1 { get; set; } = default!;
    public string? Address2 { get; set; }
    public string PostalCode { get; set; } = default!;
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = default!;
}