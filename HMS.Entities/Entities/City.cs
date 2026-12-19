using System;
using System.Collections.Generic;
using System.Text;
using HMS.Entities.BluePrint;

namespace HMS.Entities.Entities
{
    public class City:IAuditEntity,IDeletedEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public string NormalizedName { get; set; } = null!;
        public string NormalizedNameAr { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
        public string DescriptionAr { get; set; } = string.Empty;
        public string NormalizedDescription { get; set; } = null!;
        public string NormalizedDescriptionAr { get; set; } = null!;
        public bool IsDeleted { get; set; }
        public DateTime? DeletionDate { get; set; }
        public string? DeletionUser { get; set; }
        public string? CreationUser { get; set; }
        public DateTime CreationDate { get; set; }
        public string? ModificationUser { get; set; }
        public DateTime? ModificationDate { get; set; }

    }
}
