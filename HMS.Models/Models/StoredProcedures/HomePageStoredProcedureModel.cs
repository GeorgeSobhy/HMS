using System;
using System.Collections.Generic;
using System.Text;
using HMS.Entities.Entities;
using HMS.Models.Responses;

namespace HMS.Models.Models.StoredProcedures
{
    public class HomePageStoredProcedureModel
    {
        public ICollection<City> City { get; set; } = new List<City>();
    }
}
