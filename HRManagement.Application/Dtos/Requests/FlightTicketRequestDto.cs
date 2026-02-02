using HRManagement.Domain.Enums.Requests;

namespace HRManagement.Application.Dtos.Requests;

public class FlightTicketRequestDto: RequestDto
{
    public int RequestId { get; set; }
    public FlightTicketType FlightTicketType { get; set; }
    public string? DepartureCity { get; set; }
    public string? ArrivalCity { get; set; }
    public DateOnly DepartureDate { get; set; }
    public DateOnly? ReturnDate { get; set; }
}
