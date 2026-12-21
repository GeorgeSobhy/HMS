namespace HMS.Models.Responses;

public class AdminBookingResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string? BookingAgentUsername { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
}

