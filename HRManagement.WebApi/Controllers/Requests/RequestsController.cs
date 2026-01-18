using HRManagement.Application.Dtos.Requests;
using HRManagement.Application.Interfaces.Requests;
using HRManagement.Domain.Models.Requests;
using HRManagement.WebApi.Controllers.Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.WebApi.Controllers.Requests
{
    [ApiController]
    [Route("api/requests")]
    public class RequestsController
        : BaseController<IRequestService, Request, RequestDto, int>
    {
        public RequestsController(IRequestService service) : base(service) { }

        [HttpPost("Create")]
        public override Task<IActionResult> Create(RequestDto entityDto) =>
            Task.FromResult<IActionResult>(
                BadRequest("Direct creation of a Request is not allowed. Create a specific request type instead.")
            );

        [HttpPost("CreateRange")]
        public override Task<IActionResult> CreateRange(IEnumerable<RequestDto> entitiesDtos) =>
            Task.FromResult<IActionResult>(
                BadRequest("Direct creation of Requests is not allowed.")
            );
    }
}
