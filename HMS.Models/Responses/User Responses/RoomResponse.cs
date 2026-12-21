using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Models.Responses.User_Responses
{
    public class RoomResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte Capacity { get; set; }
        public byte Floor { get; set; }
        public bool IsAvailableNow { get; set; }
    }
}
