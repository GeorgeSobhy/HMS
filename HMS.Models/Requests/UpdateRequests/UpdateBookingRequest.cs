namespace HMS.Models.Requests.UpdateRequests;

public class UpdateBookingRequest
{
    public Guid Id { get; set; }
    public string? Title { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public Guid RoomId { get; set; }
}
