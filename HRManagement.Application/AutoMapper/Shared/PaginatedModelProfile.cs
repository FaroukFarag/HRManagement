using AutoMapper;
using HRManagement.Application.Dtos.Shared;
using HRManagement.Domain.Models.Shared;

namespace HRManagement.Application.AutoMapper.Shared;

public class PaginatedModelProfile : Profile
{
    public PaginatedModelProfile()
    {
        CreateMap<PaginatedModel, PaginatedModelDto>().ReverseMap();
    }
}
