using AutoMapper;
using HRManagement.Application.Dtos.Requests;
using HRManagement.Application.Dtos.Shared;
using HRManagement.Application.Interfaces.Requests;
using HRManagement.Application.Services.Abstraction;
using HRManagement.Domain.Interfaces.Repositories.Requests;
using HRManagement.Domain.Interfaces.UnitOfWork;
using HRManagement.Domain.Models.Requests;

namespace HRManagement.Application.Services.Requests;

public class RequestService(
    IRequestRepository repository,
    IUnitOfWork unitOfWork,
    IMapper mapper) :
    BaseService<Request, RequestDto, int>(repository, unitOfWork, mapper),
    IRequestService
{
    public override Task<ResultDto<RequestDto>> CreateAsync(RequestDto dto)
    {
        return Task.FromResult(new ResultDto<RequestDto>
        {
            Succeeded = false,
            Message = "Direct creation of Request is not allowed. Create a specific request type instead."
        });
    }
}
