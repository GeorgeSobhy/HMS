using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Models.Responses.User_Responses
{
    public class BookingResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string? BookingAgentUsername { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
    }
}
