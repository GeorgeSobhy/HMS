namespace HMS.Models.Responses;

public class AdminBookingResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
}

