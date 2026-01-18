using HRManagement.Application.Dtos.Requests;
using HRManagement.Application.Interfaces.Requests;
using HRManagement.Domain.Models.Requests;
using HRManagement.WebApi.Controllers.Abstraction;
using Microsoft.AspNetCore.Mvc;

[Route("api/requests/flight-ticket/[controller]")]
[ApiController]
public class FlightTicketRequestsController(
    IRequestTypeService<FlightTicketRequest, FlightTicketRequestDto, int> service
) : BaseController<IRequestTypeService<FlightTicketRequest, FlightTicketRequestDto, int>,
                   FlightTicketRequest, FlightTicketRequestDto, int>(service)
{
}