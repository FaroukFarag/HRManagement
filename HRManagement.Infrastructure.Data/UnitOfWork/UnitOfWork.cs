using HRManagement.Domain.Interfaces.UnitOfWork;
using HRManagement.Infrastructure.Data.Context;

namespace HRManagement.Infrastructure.Data.UnitOfWork;

public class UnitOfWork(HRManagementDbContext context) : IUnitOfWork
{
    private readonly HRManagementDbContext _context = context;

    public async Task<bool> Complete()
    {
        return await _context.SaveChangesAsync() >= 0;
    }
}
