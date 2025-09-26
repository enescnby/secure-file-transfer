using Secure_File_Transfer.Domain.Entities;

namespace Secure_File_Transfer.Application.Interfaces
{
    public interface IFileShareRepository : IRepository<FileShareEntity>
    {
        public Task<IEnumerable<FileShareEntity>> GetByFileIdAsync(Guid fileId);
        public Task<IEnumerable<FileShareEntity>> GetSharedWithUserAsync(Guid userId);
        public Task<IEnumerable<FileShareEntity>> GetSharedByUserAsync(Guid userId);
        public Task<IEnumerable<FileShareEntity>> GetDownloadableByUserAsync(Guid userId);
        Task<IEnumerable<FileShareEntity>> GetExpiredSharesAsync(DateTime now);
        Task SetDownloadPermissionAsync(Guid fileShareId, bool canDownload);
        Task RemoveExpiredSharesAsync(DateTime now);
    }
}