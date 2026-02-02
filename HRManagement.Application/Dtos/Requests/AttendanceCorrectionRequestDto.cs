using HRManagement.Domain.Enums.Requests;

namespace HRManagement.Application.Dtos.Requests;

public class AttendanceCorrectionRequestDto : RequestDto
{
    public int RequestId { get; set; }
    public AttendanceCorrectionType AttendanceCorrectionType { get; set; }
    public DateOnly TargetDate { get; set; }
    public TimeOnly CorrectionTime { get; set; }
}
