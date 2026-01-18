using HRManagement.Domain.Enums.Requests;
using HRManagement.Domain.Models.Employees;
using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Domain.Models.Requests;

public class Request : BaseModel<int>
{
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }


    public DateTime RequestDate { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public RequestStatus Status { get; set; }
    public RequestType Type { get; set; }

    public ICollection<Attachment> Attachments { get; set; } = [];
}
