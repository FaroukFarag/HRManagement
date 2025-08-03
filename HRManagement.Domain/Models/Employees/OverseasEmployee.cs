namespace HRManagement.Domain.Models.Employees;

public class OverseasEmployee : NonCitizenEmployee
{
    public string? IqamaNumber { get; set; }
    public string? IqamaPlaceOfIssue { get; set; }
    public DateOnly IqamaDateOfIssue { get; set; }
    public DateOnly IqamaExpiryDate { get; set; }
}
