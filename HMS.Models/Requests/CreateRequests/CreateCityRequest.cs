namespace HMS.Models.Requests.CreateRequests;

public class CreateCityRequest
{
    public string Name { get; set; } = null!;
    public string NameAr { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
    public string DescriptionAr { get; set; } = string.Empty;
}
