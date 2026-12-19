using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Models.Responses.User_Responses
{
    public class MenuResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public string Image3dUrl { get; set; } = null!;
        public ICollection<MenuFoodCategoryResponse> FoodCategories { get; set; } = null!;

    }
    public class MenuFoodCategoryResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
    }
}
