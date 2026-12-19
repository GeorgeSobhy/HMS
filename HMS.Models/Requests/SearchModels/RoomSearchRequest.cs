using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Models.Requests.SearchModels
{
    public class RoomSearchRequest
    {
        public string Name { get; set; } = string.Empty;
        public byte Capacity { get; set; }
        public byte Floor { get; set; }
    }
}
