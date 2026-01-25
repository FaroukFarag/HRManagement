using HRManagement.Domain.Models.Employees;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRManagement.Infrastructure.Data.ModelsConfigurations.Employees;

public class OverseasEmployeeConfigurations : IEntityTypeConfiguration<OverseasEmployee>
{
    public void Configure(EntityTypeBuilder<OverseasEmployee> builder)
    {
        builder.HasOne(oe => oe.Employee)
            .WithOne()
            .HasForeignKey<OverseasEmployee>(oe => oe.EmployeeId);
    }
}
