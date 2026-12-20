

using HMS.Entities.BluePrint;
using HMS.Settings.Enums;

namespace HMS.Entities.Entities
{
        public class AppFile:IDeletedEntity,IAuditEntity
    {
        public Guid Id { get; set; }

        public AppFileType ObjectType { get; set; }

        public int ObjectId { get; set; }

        public string BlobName { get; set; } = null!;

        public string FileName { get; set; } = null!;
        public int? MainEntity { get; set; }
        public IMainEntity? Entity { get; set; } = null!;

        public bool IsDeleted { get; set; }
        public DateTime? DeletionDate { get; set; }
        public string? DeletionUser { get; set; }
        public string? CreationUser { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public string? ModificationUser { get; set; }
        public DateTime? ModificationDate { get; set; }
    }

}
