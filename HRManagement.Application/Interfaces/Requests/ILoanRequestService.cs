using HRManagement.Application.Dtos.Requests;
using HRManagement.Application.Interfaces.Abstraction;
using HRManagement.Domain.Models.Requests;

namespace HRManagement.Application.Interfaces.Requests;

public interface ILoanRequestService : IBaseService<LoanRequest, LoanRequestDto, int>
{
}
