using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Domain.Models.Employees;

public class EmploymentInfo : BaseModel<int>
{
    public string JobTitle { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string EmploymentType { get; set; } = string.Empty;
    public string CompanyLocation { get; set; } = string.Empty;
    public DateOnly JoiningDate { get; set; }
    public string Grade { get; set; } = string.Empty;
    public string DirectorManager { get; set; } = string.Empty;
    public string BusinessUnit { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = null!;
}
