using HRManagement.Domain.Enums.Requests;
using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Domain.Models.Requests;

public abstract class BaseRequestTypeModel : BaseModel<int>
{
    public int RequestId { get; set; }
    public Request? Request { get; set; }

    public abstract RequestType RequestType { get; }
}
