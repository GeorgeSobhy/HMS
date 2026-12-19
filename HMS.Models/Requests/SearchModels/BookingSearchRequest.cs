using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Models.Requests.SearchModels
{
    public class BookingSearchRequest
    {
        public string? Title { get; set; }
        public DateTime StartDateTime { get; set; }
    }
}
