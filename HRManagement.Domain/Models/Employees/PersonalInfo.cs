using HRManagement.Domain.Enums.Employees;
using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Domain.Models.Employees;

public class PersonalInfo : BaseModel<int>
{
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public MaritalStatus MaritalStatus { get; set; }
    public Religion Religion { get; set; }
    public string Nationality { get; set; } = string.Empty;
    public string BusinessEmail { get; set; } = string.Empty;
    public string PersonalEmail { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactRelationship { get; set; }
    public string? EmergencyContactMobileNumber { get; set; }
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = default!;
}
