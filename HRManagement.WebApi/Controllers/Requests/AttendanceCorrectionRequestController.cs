using HRManagement.Application.Dtos.Requests;
using HRManagement.Application.Interfaces.Requests;
using HRManagement.Domain.Models.Requests;
using HRManagement.WebApi.Controllers.Abstraction;
using Microsoft.AspNetCore.Mvc;

[Route("api/requests/attendance-correction/[controller]")]
[ApiController]
public class AttendanceCorrectionRequestsController(
    IRequestTypeService<AttendanceCorrectionRequest, AttendanceCorrectionRequestDto, int> service
) : BaseController<IRequestTypeService<AttendanceCorrectionRequest, AttendanceCorrectionRequestDto, int>,
                   AttendanceCorrectionRequest, AttendanceCorrectionRequestDto, int>(service)
{
}