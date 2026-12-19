using System;
using System.Collections.Generic;
using System.Text;
using HMS.Entities.Entities;

namespace HMS.Entities.BluePrint
{
    public interface IHasFile
    {
        public int? FileId { get; set; }
        public AppFile? File { get; set; }

    }
}
