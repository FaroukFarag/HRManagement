using AutoMapper;
using HRManagement.Application.Dtos.Requests;
using HRManagement.Application.Dtos.Shared;
using HRManagement.Application.Interfaces.Requests;
using HRManagement.Application.Services.Abstraction;
using HRManagement.Domain.Enums.Requests;
using HRManagement.Domain.Interfaces.Repositories.Abstraction;
using HRManagement.Domain.Interfaces.UnitOfWork;
using HRManagement.Domain.Models.Requests;

namespace HRManagement.Application.Services.Requests;

public class RequestTypeService<TEntity, TEntityDto, TPrimaryKey>(
    IBaseRepository<TEntity, TPrimaryKey> repository,
    IBaseRepository<Request, int> requestRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper
    )
    : BaseService<TEntity, TEntityDto, TPrimaryKey>(repository, unitOfWork, mapper),
      IRequestTypeService<TEntity, TEntityDto, TPrimaryKey>
    where TEntity : BaseRequestTypeModel
    where TEntityDto : RequestDto
{
    private readonly IBaseRepository<Request, int> _requestRepository = requestRepository;
    private readonly IMapper _mapper = mapper;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public override async Task<ResultDto<TEntityDto>> CreateAsync(TEntityDto entityDto)
    {
        return await ExecuteServiceCallAsync(
            operationName: $"Create {typeof(TEntity).Name} with base Request",
            action: async () =>
            {
                var entity = _mapper.Map<TEntity>(entityDto);


                var baseRequest = new Request
                {
                    RequestDate = DateTime.UtcNow,
                    Status = RequestStatus.Pending,
                    EmployeeId = entityDto.EmployeeId,
                    Type = entity.RequestType
                };

                await _requestRepository.CreateAsync(baseRequest);
                await _unitOfWork.Complete();

                entity.RequestId = baseRequest.Id;

                await base.CreateAsync(_mapper.Map<TEntityDto>(entity));

                return _mapper.Map<TEntityDto>(entity);
            });
    }

}
