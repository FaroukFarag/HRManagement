using HRManagement.Domain.Enums.Employees;
using HRManagement.Domain.Interfaces.Strategies.Employees;
using HRManagement.Infrastructure.Data.Context;

namespace HRManagement.Infrastructure.Data.Strategies.Employees;

public class ResidentResidencyStrategy(HRManagementDbContext context) : IResidencyStrategy
{
    private readonly HRManagementDbContext _context = context;

    public bool CanHandle(ResidencyStatus residencyStatus) => residencyStatus == ResidencyStatus.Resident;

    public string GetResidencyStatus() => "Resident";

    public bool IsValid(int employeeId)
    {
        var resident = _context.ResidentEmployees
            .FirstOrDefault(re => re.EmployeeId == employeeId);

        return resident?.IqamaExpiryDate > DateOnly.FromDateTime(DateTime.Today);
    }
}
