using HRManagement.Application.Dtos.Requests;
using HRManagement.Application.Interfaces.Requests;
using HRManagement.Domain.Models.Requests;
using HRManagement.WebApi.Controllers.Abstraction;
using Microsoft.AspNetCore.Mvc;

[Route("api/requests/custom/[controller]")]
[ApiController]
public class CustomRequestsController( IRequestTypeService<CustomRequest, CustomRequestDto, int> service ) 
    : BaseController<IRequestTypeService<CustomRequest, CustomRequestDto, int>, CustomRequest, CustomRequestDto, int>(service)
{
}