namespace HRManagement.Domain.Models.Employees;

public abstract class NonCitizenEmployee : EmployeeResidencyDetails
{
    public string Nationality { get; set; } = default!;
    public string? PassportNumber { get; set; }
    public string? PassportPlaceOfIssue { get; set; }
    public DateOnly PassportDateOfIssue { get; set; }
    public DateOnly PassportExpiryDate { get; set; }
    public string HomeCity { get; set; } = default!;
    public string HomeAddress1 { get; set; } = default!;
    public string? HomeAddress2 { get; set; }
}
