using HRManagement.Domain.Models.Employees;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRManagement.Infrastructure.Data.ModelsConfigurations.Employees;

public class ResidentEmployeeConfigurations : IEntityTypeConfiguration<ResidentEmployee>
{
    public void Configure(EntityTypeBuilder<ResidentEmployee> builder)
    {
        builder.HasOne(re => re.Employee)
            .WithOne()
            .HasForeignKey<ResidentEmployee>(re => re.EmployeeId);
    }
}
