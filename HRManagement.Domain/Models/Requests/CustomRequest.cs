using HRManagement.Domain.Enums.Requests;

namespace HRManagement.Domain.Models.Requests;

public class CustomRequest : BaseRequestTypeModel
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public override RequestType RequestType => RequestType.Custom;
}
