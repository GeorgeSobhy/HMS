using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using HMS.Entities.Entities;

namespace HMS.Models.Responses
{
    public class HomePageResponse
    {
        public ICollection<HomePageRestaurantResponse> PopularRestaurants { get; set; } = new List<HomePageRestaurantResponse>();
        public ICollection<HomePageCuisineResponse> PopularCuisines { get; set; } = new List<HomePageCuisineResponse>();
    }
    public class HomePageRestaurantResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? ImageUrl { get; set; }

    }
    public class HomePageCuisineResponse : IHaseImageUrl
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
         
        public string? ImageUrl { get; set; }
    }
}
