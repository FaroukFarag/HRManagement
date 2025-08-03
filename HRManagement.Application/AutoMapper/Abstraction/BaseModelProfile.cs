using AutoMapper;
using HRManagement.Application.Dtos.Abstraction;
using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Application.AutoMapper.Abstraction;

public class BaseModelProfile : Profile
{
    public BaseModelProfile()
    {
        CreateMap(typeof(BaseModel<>), typeof(BaseModelDto<>)).ReverseMap();
    }
}
