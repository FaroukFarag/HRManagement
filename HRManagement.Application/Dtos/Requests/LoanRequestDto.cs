using HRManagement.Domain.Enums.Requests;

namespace HRManagement.Application.Dtos.Requests;

public class LoanRequestDto : RequestDto
{
    public int RequestId { get; set; }

    public decimal Amount { get; set; }
    public DateOnly DeductionStartMonth { get; set; }
    public decimal MonthlyInstallment { get; set; }
    public int InstallmentMonths { get; set; }
}
