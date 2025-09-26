namespace Secure_File_Transfer.Domain.Entities
{
    public class FileShareEntity
    {
        public Guid FileShareId { get; set; }
        public Guid FileId { get; set; }
        public Guid SharedBy { get; set; }
        public Guid SharedWith { get; set; }
        public string SharedByEmail { get; set; } = null!;
        public string SharedWithEmail { get; set; } = null!;
        public bool CanDownload { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }

        public FileEntity File { get; set; } = null!;
        public UserEntity SharedByUser { get; set; } = null!;
        public UserEntity SharedWithUser { get; set; } = null!;
    }
}