using HRManagement.Domain.Enums.Requests;

namespace HRManagement.Application.Dtos.Requests;

public class LeaveRequestDto : RequestDto
{
    public int RequestId { get; set; }

    public LeaveType LeaveType { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
