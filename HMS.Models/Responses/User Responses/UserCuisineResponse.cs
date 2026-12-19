using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using HMS.Models.Models;

namespace HMS.Models.Responses
{
    public class UserCuisineResponse : IBaseResponse, IHaseImageUrl
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? ImageUrl { get; set; }

        public ICollection<string> Notes { get; set; } = new List<string>();


    }


}

