namespace HMS.Models.Responses;

public class AdminRoomResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public byte Capacity { get; set; }
    public byte Floor { get; set; }

}
