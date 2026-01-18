using HRManagement.Application.Dtos.Requests;
using HRManagement.Application.Interfaces.Requests;
using HRManagement.Domain.Models.Requests;
using HRManagement.WebApi.Controllers.Abstraction;
using Microsoft.AspNetCore.Mvc;

[Route("api/requests/loan/[controller]")]
[ApiController]
public class LoanRequestsController(
    IRequestTypeService<LoanRequest, LoanRequestDto, int> service
) : BaseController<IRequestTypeService<LoanRequest, LoanRequestDto, int>,
                   LoanRequest, LoanRequestDto, int>(service)
{

}