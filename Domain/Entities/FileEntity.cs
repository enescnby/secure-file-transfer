namespace Secure_File_Transfer.Domain.Entities
{
    public class FileEntity
    {
        public Guid FileId { get; private set; } = Guid.NewGuid();
        public string Filename { get; set; } = null!;
        public Guid OwnerId { get; set; }
        public long Size { get; set; }
        public string Path { get; set; } = null!;
        public DateTime UploadedAt { get; set; }
        public DateTime ExpirationTime { get; set; }
        public string ContentType { get; set; } = null!;
        public string? Description { get; set; }
        public int DownloadCount { get; set; }
        public bool Encrypted { get; set; }
        public string FileHash { get; set; } = null!;
        public bool IsAvailable { get; set; }
        public DateTime UpdatedAt { get; set; }

        public UserEntity Owner { get; set; } = null!;
        public ICollection<FileShareEntity> Shares { get; set; } = new List<FileShareEntity>();
    }
}