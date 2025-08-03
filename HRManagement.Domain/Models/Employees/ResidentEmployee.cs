namespace HRManagement.Domain.Models.Employees;

public class ResidentEmployee : NonCitizenEmployee
{
    public string IqamaNumber { get; set; } = default!;
    public string IqamaPlaceOfIssue { get; set; } = default!;
    public DateOnly IqamaDateOfIssue { get; set; }
    public DateOnly IqamaExpiryDate { get; set; }
}
