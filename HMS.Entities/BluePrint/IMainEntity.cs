using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using HMS.Entities.Entities;

namespace HMS.Entities.BluePrint
{
    public interface IMainEntity
    {
        public Guid Id { get; set; }


        public bool IsDeleted { get; set; }
        public DateTime? DeletionDate { get; set; }
        public string? DeletionUser { get; set; }
        public string? CreationUser { get; set; }
        public DateTime CreationDate { get; set; }
        public string? ModificationUser { get; set; }
        public DateTime? ModificationDate { get; set; }
    }
}
