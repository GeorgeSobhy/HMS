namespace HMS.Models.Requests.CreateRequests;

public class CreateBookingRequest
{
    public string? Title { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public Guid RoomId { get; set; }
}
