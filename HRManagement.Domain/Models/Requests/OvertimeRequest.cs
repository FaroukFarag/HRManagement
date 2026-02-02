using HRManagement.Domain.Enums.Requests;

namespace HRManagement.Domain.Models.Requests;

public class OvertimeRequest : BaseRequestTypeModel
{
    public override RequestType RequestType => RequestType.Overtime;
    public OvertimeType OvertimeType { get; set; }
    public DateOnly OvertimeDate {  get; set; }
    public TimeOnly OvertimeDuration { get; set; }
}
