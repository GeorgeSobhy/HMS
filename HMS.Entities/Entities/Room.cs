using System;
using System.Collections.Generic;
using System.Text;
using HMS.Entities.BluePrint;

namespace HMS.Entities.Entities
{
    public class Room:IAuditEntity,IDeletedEntity,IMainEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte Capacity { get; set; }
        public byte Floor { get; set; }
        public ICollection<AppFile> Images { get; set; } = [];
        public ICollection<AppBooking> Bookings { get; set; } = [];

        public bool IsDeleted { get; set; }
        public DateTime? DeletionDate { get; set; }
        public string? DeletionUser { get; set; }
        public string? CreationUser { get; set; }
        public DateTime CreationDate { get; set; }
        public string? ModificationUser { get; set; }
        public DateTime? ModificationDate { get; set; }

    }
}
