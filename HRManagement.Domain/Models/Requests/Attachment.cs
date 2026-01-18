using HRManagement.Domain.Models.Abstraction;

namespace HRManagement.Domain.Models.Requests;

public class Attachment : BaseModel<int>
{
    public string? FileName { get; set; }         
    public string? FilePath { get; set; }         
    public string? ContentType { get; set; }      
    public long FileSize { get; set; }           
    public DateTime UploadedAt { get; set; }
}
