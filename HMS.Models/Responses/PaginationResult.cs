using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Models.Responses
{
    public class PaginatedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = [];

        public int CurrentPage { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }

        public int TotalPages =>
            (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
