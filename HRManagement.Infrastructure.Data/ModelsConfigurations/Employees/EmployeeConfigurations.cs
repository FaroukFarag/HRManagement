using HRManagement.Domain.Models.Employees;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRManagement.Infrastructure.Data.ModelsConfigurations.Employees;

public class EmployeeConfigurations : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.HasOne(e => e.PersonalInfo)
            .WithOne(pi => pi.Employee)
            .HasForeignKey<PersonalInfo>(pi => pi.EmployeeId);

        builder.HasOne(e => e.EmploymentInfo)
            .WithOne(ei => ei.Employee)
            .HasForeignKey<EmploymentInfo>(ei => ei.EmployeeId);

        builder.HasOne(e => e.ContractInfo)
            .WithOne(ci => ci.Employee)
            .HasForeignKey<ContractInfo>(ci => ci.EmployeeId);

        builder.HasOne(e => e.SalaryInfo)
            .WithOne(si => si.Employee)
            .HasForeignKey<SalaryInfo>(si => si.EmployeeId);

        builder.HasOne(e => e.ResidencyInfo)
            .WithOne(ri => ri.Employee)
            .HasForeignKey<ResidencyInfo>(ri => ri.EmployeeId);

        builder.HasMany(e => e.Allowances)
            .WithOne(a => a.Employee)
            .HasForeignKey(a => a.EmployeeId);

        builder.HasMany(e => e.Insurances)
            .WithOne(i => i.Employee)
            .HasForeignKey(i => i.EmployeeId);
    }
}
