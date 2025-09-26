namespace Secure_File_Transfer.Domain.Entities
{
    public class UserEntity
    {
        public Guid UserID { get; private set; }
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<FileEntity> Files { get; set; } = new List<FileEntity>();
        public ICollection<FileShareEntity> SharedFiles { get; set; } = new List<FileShareEntity>();
    }
}