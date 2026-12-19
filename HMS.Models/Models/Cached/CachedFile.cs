using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Models.Models.Cached
{
    public class CachedFile
    {
        public byte[] Bytes { get; set; } = default!;

        public string ContentType { get; set; } = default!;

        public string FileName { get; set; } = default!;
    }
}
