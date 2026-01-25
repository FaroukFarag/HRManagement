using HRManagement.Domain.Models.Employees;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRManagement.Infrastructure.Data.ModelsConfigurations.Employees;

public class CitizenEmployeeConfigurations : IEntityTypeConfiguration<CitizenEmployee>
{
    public void Configure(EntityTypeBuilder<CitizenEmployee> builder)
    {
        builder.HasOne(ce => ce.Employee)
            .WithOne()
            .HasForeignKey<CitizenEmployee>(ce => ce.EmployeeId);
    }
}
