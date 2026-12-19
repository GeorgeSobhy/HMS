using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Models.Responses
{
    public class PartialSuccess
    {
        public bool AllSucceeded { get; set; }
        public List<int> FailedIngredientIds { get; set; } = new();
    }
}
