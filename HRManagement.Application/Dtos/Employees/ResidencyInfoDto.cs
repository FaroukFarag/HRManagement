namespace HRManagement.Application.Dtos.Employees;

public class ResidencyInfoDto
{
    public string City { get; set; } = string.Empty;
    public string Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; }
    public string PostalCode { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
}
