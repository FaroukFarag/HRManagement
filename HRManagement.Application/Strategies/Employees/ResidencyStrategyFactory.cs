using HRManagement.Domain.Enums.Employees;
using HRManagement.Domain.Interfaces.Strategies.Employees;

namespace HRManagement.Application.Strategies.Employees;

public class ResidencyStrategyFactory(IEnumerable<IResidencyStrategy> strategies)
{
    private readonly IEnumerable<IResidencyStrategy> _strategies = strategies;

    public IResidencyStrategy GetStrategy(ResidencyStatus residencyStatus)
    {
        var strategy = _strategies.FirstOrDefault(s => s.CanHandle(residencyStatus));

        return strategy ?? throw new InvalidOperationException($"No strategy found for residency status: {residencyStatus}");
    }
}
