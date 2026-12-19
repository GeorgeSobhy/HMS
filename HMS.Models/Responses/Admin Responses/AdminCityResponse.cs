namespace HMS.Models.Responses;

public class AdminCityResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string NameAr { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
    public string DescriptionAr { get; set; } = string.Empty;

}
