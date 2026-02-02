using HRManagement.Application.Dtos.Abstraction;
using HRManagement.Domain.Enums.Requests;
using HRManagement.Domain.Models.Employees;
using HRManagement.Domain.Models.Requests;

namespace HRManagement.Application.Dtos.Requests;

public class RequestDto : BaseModelDto<int>
{
    public int EmployeeId { get; set; }
    public DateTime RequestDate { get; set; }
    public RequestStatus Status { get; set; }
    public ICollection<Attachment> Attachments { get; set; } = [];
    public RequestType Type { get; }
}