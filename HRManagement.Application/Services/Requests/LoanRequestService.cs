using AutoMapper;
using HRManagement.Application.Dtos.Requests;
using HRManagement.Application.Services.Abstraction;
using HRManagement.Domain.Interfaces.Repositories.Abstraction;
using HRManagement.Domain.Interfaces.Repositories.Requests;
using HRManagement.Domain.Interfaces.UnitOfWork;
using HRManagement.Domain.Models.Requests;

namespace HRManagement.Application.Services.Requests;

public class LoanRequestService(IBaseRepository<LoanRequest, int> repository,
                          IRequestRepository requestRepository,
                          IUnitOfWork unitOfWork,
                          IMapper mapper)
        : RequestTypeService<LoanRequest, LoanRequestDto, int>(repository, requestRepository, unitOfWork, mapper)
{
}

