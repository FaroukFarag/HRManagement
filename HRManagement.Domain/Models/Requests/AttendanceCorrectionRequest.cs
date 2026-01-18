using HRManagement.Domain.Enums.Requests;

namespace HRManagement.Domain.Models.Requests;

public class AttendanceCorrectionRequest : BaseRequestTypeModel
{
    public AttendanceCorrectionType AttendanceCorrectionType { get; set; }
    public DateOnly TargetDate { get; set; }
    public TimeOnly CorrectionTime { get; set; }
    public override RequestType RequestType => RequestType.Attendance;
}
