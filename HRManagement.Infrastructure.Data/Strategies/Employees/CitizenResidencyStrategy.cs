using HRManagement.Domain.Enums.Employees;
using HRManagement.Domain.Interfaces.Strategies.Employees;
using HRManagement.Infrastructure.Data.Context;

namespace HRManagement.Infrastructure.Data.Strategies.Employees;

public class CitizenResidencyStrategy(HRManagementDbContext context) : IResidencyStrategy
{
    private readonly HRManagementDbContext _context = context;

    public bool CanHandle(ResidencyStatus residencyStatus) => residencyStatus == ResidencyStatus.Citizen;

    public string GetResidencyStatus() => "Citizen";

    public bool IsValid(int employeeId)
    {
        var citizen = _context.CitizenEmployees
            .FirstOrDefault(ce => ce.EmployeeId == employeeId);

        return citizen?.NationalIdExpiryDate > DateOnly.FromDateTime(DateTime.Today);
    }
}

