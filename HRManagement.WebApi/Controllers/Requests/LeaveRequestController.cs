using HRManagement.Application.Dtos.Requests;
using HRManagement.Application.Interfaces.Requests;
using HRManagement.Domain.Models.Requests;
using HRManagement.WebApi.Controllers.Abstraction;
using Microsoft.AspNetCore.Mvc;

[Route("api/requests/leave/[controller]")]
[ApiController]
public class LeaveRequestsController(
    IRequestTypeService<LeaveRequest, LeaveRequestDto, int> service
) : BaseController<IRequestTypeService<LeaveRequest, LeaveRequestDto, int>,
                   LeaveRequest, LeaveRequestDto, int>(service)
{

}