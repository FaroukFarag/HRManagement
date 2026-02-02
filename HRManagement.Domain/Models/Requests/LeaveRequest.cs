using HRManagement.Domain.Enums.Requests;

namespace HRManagement.Domain.Models.Requests;

public class LeaveRequest : BaseRequestTypeModel
{
    public override RequestType RequestType => RequestType.Leave;
    public LeaveType LeaveType { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

}
