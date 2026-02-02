using HRManagement.Domain.Enums.Requests;

namespace HRManagement.Domain.Models.Requests;

public class FlightTicketRequest : BaseRequestTypeModel
{
    public override RequestType RequestType => RequestType.FlightTicket;
    public FlightTicketType FlightTicketType{ get; set; }
    public string? DepartureCity { get; set; } = default!;
    public string? ArrivalCity { get; set; } = default!;
    public DateOnly DepartureDate { get; set; } = default!;
    public DateOnly? ReturnDate { get; set; }
}
