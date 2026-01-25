using HRManagement.Domain.Enums.Employees;
using HRManagement.Domain.Interfaces.Strategies.Employees;
using HRManagement.Infrastructure.Data.Context;

namespace HRManagement.Infrastructure.Data.Strategies.Employees;

public class OverseasResidencyStrategy(HRManagementDbContext context) : IResidencyStrategy
{
    private readonly HRManagementDbContext _context = context;

    public bool CanHandle(ResidencyStatus residencyStatus) => residencyStatus == ResidencyStatus.OverSeasEmployee;

    public string GetResidencyStatus() => "Overseas";

    public bool IsValid(int employeeId)
    {
        var overseas = _context.OverseasEmployees
            .FirstOrDefault(ce => ce.EmployeeId == employeeId);

        return overseas?.IqamaExpiryDate > DateOnly.FromDateTime(DateTime.Today);
    }
}
