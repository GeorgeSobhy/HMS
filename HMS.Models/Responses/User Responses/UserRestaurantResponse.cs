
using HMS.Entities.Entities;

namespace HMS.Models.Responses
{
    public class UserRestaurantResponse 
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public int ReviewsCounter { get; set; } = 0;
        public double DistanceFromUser { get; set; } = 0;
        public decimal Rates { get; set; } = decimal.Zero;
        public long OrderCount {  get; set; }
        public ICollection<UserRestaurantFoodCategoryResponse> Categories { get; set; } = null!;

    }
    public class UserRestaurantFoodCategoryResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
