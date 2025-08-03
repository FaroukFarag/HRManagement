using HRManagement.Domain.Models.Employees;
using HRManagement.Domain.Models.Roles;
using HRManagement.Domain.Models.Users;
using HRManagement.Infrastructure.Data.ModelsConfigurations.Employees;
using HRManagement.Infrastructure.Data.ModelsConfigurations.Roles;
using HRManagement.Infrastructure.Data.ModelsConfigurations.Users;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HRManagement.Infrastructure.Data.Context;

public class HRManagementDbContext(DbContextOptions options) : IdentityDbContext<User, Role, int>(options)
{
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Allowance> Allowances { get; set; }
    public DbSet<Insurance> Insurances { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new UserConfigurations());
        modelBuilder.ApplyConfiguration(new RoleConfigurations());
        modelBuilder.ApplyConfiguration(new EmployeeConfigurations());
    }
}
