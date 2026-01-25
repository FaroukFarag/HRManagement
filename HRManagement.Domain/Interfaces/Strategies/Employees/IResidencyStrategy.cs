using HRManagement.Domain.Enums.Employees;

namespace HRManagement.Domain.Interfaces.Strategies.Employees;

public interface IResidencyStrategy
{
    string GetResidencyStatus();
    bool IsValid(int employeeId);
    bool CanHandle(ResidencyStatus residencyStatus);
}
