namespace HMS.Models.Requests.UpdateRequests;

public class UpdateRoomRequest
{

    public Guid Id { get; set; }
    public string? Title { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
}
