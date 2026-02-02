using HRManagement.Domain.Enums.Requests;

namespace HRManagement.Domain.Models.Requests;

public class LoanRequest : BaseRequestTypeModel
{
    public override RequestType RequestType => RequestType.Loan;
    public decimal Amount { get; set; }        
    public DateOnly DeductionStartMonth { get; set; } 
    public decimal MonthlyInstallment { get; set; } 
    public int InstallmentMonths { get; set; }
}
