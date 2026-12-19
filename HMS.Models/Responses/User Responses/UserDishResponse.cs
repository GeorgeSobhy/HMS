using System;
using System.Collections.Generic;

using System.Text;
using HMS.Entities.Entities;
using HMS.Settings.Enums;

namespace HMS.Models.Responses
{
    public class UserDishResponse
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
    }

}
