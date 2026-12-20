using HMS.Entities.BluePrint;
using HMS.Entities.Identity;
using HMS.Settings.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace HMS.Entities.Entities
{
    public class AppBooking:IAuditEntity,IDeletedEntity,IMainEntity
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = null!;
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Confirmed;
        public DateTime? CancellationDateTime { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string BookingAgentId { get; set; } = null!;
        public ApplicationUser BookingAgent { get; set; } = null!;
        public Guid RoomId { get; set; }
        public Room Room { get; set; } = null!;

        public bool IsDeleted { get; set; }
        public DateTime? DeletionDate { get; set; }
        public string? DeletionUser { get; set; }
        public string? CreationUser { get; set; }
        public DateTime CreationDate { get; set; }
        public string? ModificationUser { get; set; }
        public DateTime? ModificationDate { get; set; }

    }
}
