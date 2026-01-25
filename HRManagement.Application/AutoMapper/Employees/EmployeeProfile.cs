using AutoMapper;
using HRManagement.Application.Dtos.Employees;
using HRManagement.Domain.Models.Employees;

namespace HRManagement.Application.AutoMapper.Employees;

public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        CreateMap<Employee, EmployeeDto>().ReverseMap();

        CreateMap<CitizenEmployee, EmployeeDto>()
            .ForMember(dest => dest.NationalId, opt => opt.MapFrom(src => src.NationalId))
            .ForMember(dest => dest.NationalIdPlaceOfIssue, opt => opt.MapFrom(src => src.NationalIdPlaceOfIssue))
            .ForMember(dest => dest.NationalIdDateOfIssue, opt => opt.MapFrom(src => src.NationalIdDateOfIssue))
            .ForMember(dest => dest.NationalIdExpiryDate, opt => opt.MapFrom(src => src.NationalIdExpiryDate));

        CreateMap<ResidentEmployee, EmployeeDto>()
            .ForMember(dest => dest.IqamaNumber, opt => opt.MapFrom(src => src.IqamaNumber))
            .ForMember(dest => dest.IqamaPlaceOfIssue, opt => opt.MapFrom(src => src.IqamaPlaceOfIssue))
            .ForMember(dest => dest.IqamaDateOfIssue, opt => opt.MapFrom(src => src.IqamaDateOfIssue))
            .ForMember(dest => dest.IqamaExpiryDate, opt => opt.MapFrom(src => src.IqamaExpiryDate));

        CreateMap<OverseasEmployee, EmployeeDto>()
            .ForMember(dest => dest.IqamaNumber, opt => opt.MapFrom(src => src.IqamaNumber))
            .ForMember(dest => dest.IqamaPlaceOfIssue, opt => opt.MapFrom(src => src.IqamaPlaceOfIssue))
            .ForMember(dest => dest.IqamaDateOfIssue, opt => opt.MapFrom(src => src.IqamaDateOfIssue))
            .ForMember(dest => dest.IqamaExpiryDate, opt => opt.MapFrom(src => src.IqamaExpiryDate));

        CreateMap<CreateEmployeeDto, Employee>();
        CreateMap<Employee, CreateEmployeeDto>();

        CreateMap<PersonalInfo, PersonalInfoDto>().ReverseMap();
        CreateMap<EmploymentInfo, EmploymentInfoDto>().ReverseMap();
        CreateMap<ContractInfo, ContractInfoDto>().ReverseMap();
        CreateMap<PersonalInfo, PersonalInfoDto>().ReverseMap();
        CreateMap<SalaryInfo, SalaryInfoDto>().ReverseMap();
        CreateMap<ResidencyInfo, ResidencyInfoDto>().ReverseMap();

        CreateMap<Allowance, AllowanceDto>().ReverseMap();
        CreateMap<Insurance, InsuranceDto>().ReverseMap();
    }
}
