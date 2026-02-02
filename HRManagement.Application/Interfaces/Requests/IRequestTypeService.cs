using HRManagement.Application.Interfaces.Abstraction;
using HRManagement.Domain.Models.Requests;

namespace HRManagement.Application.Interfaces.Requests;

public interface IRequestTypeService<TEntity, TEntityDto, TPrimaryKey>
    : IBaseService<TEntity, TEntityDto, TPrimaryKey>
    where TEntity : BaseRequestTypeModel
    where TEntityDto : class
{ }
