using Secure_File_Transfer.Domain.Entities;

namespace Secure_File_Transfer.Application.Interfaces
{
    public interface IFileRepository : IRepository<FileEntity>
    {

        public Task<IEnumerable<FileEntity>> GetByOwnerIdAsync(Guid ownerId);
        public Task<IEnumerable<FileEntity>> GetExpiredFilesByOwnerIdAsync(Guid ownerId);
        public Task<IEnumerable<FileEntity>> GetSharedFilesByOwnerIdAsync(Guid ownerId);
        public Task IncrementDownloadCountAsync(Guid fileId);
        public Task<IEnumerable<FileEntity>> GetAllExpiredFilesAsync();
        public Task SetAvailabilityAsync(Guid fileId, bool isAvailable);
        public Task<FileEntity?> GetByHashAsync(string fileHash);
    }
}