using HRManagement.Domain.Enums.Requests;

namespace HRManagement.Application.Dtos.Requests;

public class OvertimeRequestDto : RequestDto
{
    public int RequestId { get; set; }
    public OvertimeType OvertimeType { get; set; }
    public DateOnly OvertimeDate { get; set; }
    public TimeOnly OvertimeDuration { get; set; }
}
