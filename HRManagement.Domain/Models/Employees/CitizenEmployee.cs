namespace HRManagement.Domain.Models.Employees;

public class CitizenEmployee : EmployeeResidencyDetails
{
    public string NationalId { get; set; } = default!;
    public string NationalIdPlaceOfIssue { get; set; } = default!;
    public DateOnly NationalIdDateOfIssue { get; set; }
    public DateOnly NationalIdExpiryDate { get; set; }
}
