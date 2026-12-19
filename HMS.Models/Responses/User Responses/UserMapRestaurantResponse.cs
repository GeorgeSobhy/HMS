
using HMS.Entities.Entities;

namespace HMS.Models.Responses
{
    public class UserMapRestaurantResponse 
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? LogoImageUrl { get; set; }
        public int ReviewsCounter { get; set; } = 0;
        public double DistanceFromUser { get; set; } = 0;
        public decimal Rates { get; set; } = decimal.Zero;
        public long OrderCount {  get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

    }
    public class UserRestaurantRestaurantCategoryResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
