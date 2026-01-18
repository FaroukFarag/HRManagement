using AutoMapper;
using HRManagement.Application.Dtos.Requests;
using HRManagement.Domain.Models.Requests;

namespace HRManagement.Application.AutoMapper.Employees;

public class RequestProfile : Profile
{
    public RequestProfile()

    {
        //CreateMap<RequestDto, Request>()
        //    .ForMember(dest => dest.EmployeeId, opt => opt.MapFrom(src => src.EmployeeId))
        //    .ReverseMap();

        CreateMap<RequestDto, Request>()
            .ForMember(dest => dest.EmployeeId, opt => opt.MapFrom(src => src.EmployeeId))
            .ReverseMap();

        CreateMap<FlightTicketRequest, FlightTicketRequestDto>().ReverseMap();
        CreateMap<AttendanceCorrectionRequest, AttendanceCorrectionRequestDto>().ReverseMap();
        CreateMap<CustomRequest, CustomRequestDto>().ReverseMap();
        CreateMap<LeaveRequest, LeaveRequestDto>().ReverseMap();
        CreateMap<LoanRequest, LoanRequestDto>().ReverseMap();
        CreateMap<OvertimeRequest, OvertimeRequestDto>().ReverseMap();
    }
}
