namespace HMS.Models.Requests.CreateRequests;

public class CreateRoomRequest
{
    public string Name { get; set; } = string.Empty;
    public byte Capacity { get; set; }
    public byte Floor { get; set; }
}
