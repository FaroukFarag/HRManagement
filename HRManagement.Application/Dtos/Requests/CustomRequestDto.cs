using HRManagement.Domain.Enums.Requests;

namespace HRManagement.Application.Dtos.Requests;

public class CustomRequestDto : RequestDto
{
    public int RequestId { get; set; }

    public string? Title { get; set; }
    public string? Description { get; set; }
}
