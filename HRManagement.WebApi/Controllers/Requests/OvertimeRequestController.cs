using HRManagement.Application.Dtos.Requests;
using HRManagement.Application.Interfaces.Requests;
using HRManagement.Domain.Models.Requests;
using HRManagement.WebApi.Controllers.Abstraction;
using Microsoft.AspNetCore.Mvc;

[Route("api/requests/overtime/[controller]")]
[ApiController]
public class OvertimeRequestsController(
    IRequestTypeService<OvertimeRequest, OvertimeRequestDto, int> service
) : BaseController<IRequestTypeService<OvertimeRequest, OvertimeRequestDto, int>,
                   OvertimeRequest, OvertimeRequestDto, int>(service)
{

}