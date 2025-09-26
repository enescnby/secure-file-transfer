using Microsoft.EntityFrameworkCore;
using Secure_File_Transfer.Application.Interfaces;
using Secure_File_Transfer.Domain.Entities;

namespace Secure_File_Transfer.Infrastructure.Persistence.Repositories
{
    public class FileShareRepository(ApplicationDbContext _context) : IFileShareRepository
    {
        public async Task<FileShareEntity?> GetByIdAsync(Guid fileShareId) =>
            await _context.FileShares.FirstOrDefaultAsync(fs => fs.FileShareId == fileShareId);

        public async Task<IEnumerable<FileShareEntity>> GetAllAsync() =>
            await _context.FileShares.ToListAsync();

        public async Task<IEnumerable<FileShareEntity>> FindAsync(System.Linq.Expressions.Expression<Func<FileShareEntity, bool>> predicate) =>
            await _context.FileShares.Where(predicate).ToListAsync();

        public async Task AddAsync(FileShareEntity entity)
        {
            await _context.FileShares.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task AddRangeAsync(IEnumerable<FileShareEntity> entities)
        {
            await _context.FileShares.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(FileShareEntity entity)
        {
            _context.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(FileShareEntity entity)
        {
            _context.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveRangeAsync(IEnumerable<FileShareEntity> entities)
        {
            _context.RemoveRange(entities);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<FileShareEntity>> GetByFileIdAsync(Guid fileId) =>
            await _context.FileShares.Where(fs => fs.FileId == fileId).ToListAsync();

        public async Task<IEnumerable<FileShareEntity>> GetSharedWithUserAsync(Guid userId) =>
            await _context.FileShares.Where(fs => fs.SharedWith == userId).ToListAsync();

        public async Task<IEnumerable<FileShareEntity>> GetSharedByUserAsync(Guid userId) =>
            await _context.FileShares.Where(fs => fs.SharedBy == userId).ToListAsync();

        public async Task<IEnumerable<FileShareEntity>> GetDownloadableByUserAsync(Guid userId) =>
            await _context.FileShares.Where(fs => fs.CanDownload == true && fs.SharedWith == userId).ToListAsync();

        public async Task<IEnumerable<FileShareEntity>> GetExpiredSharesAsync(DateTime now) =>
            await _context.FileShares.Where(fs => fs.ExpiresAt <= now).ToListAsync();

        public async Task SetDownloadPermissionAsync(Guid fileShareId, bool canDownload)
        {
            var fileShare = await _context.FileShares.FindAsync(fileShareId)
                            ?? throw new KeyNotFoundException("File share not found");
            fileShare.CanDownload = canDownload;
            await _context.SaveChangesAsync();
        }

        public async Task RemoveExpiredSharesAsync(DateTime now)
        {
            var expiredShares = await _context.FileShares.Where(fs => fs.ExpiresAt <= now).ToListAsync();
            if (expiredShares.Count == 0)
                return;
            _context.RemoveRange(expiredShares);
            await _context.SaveChangesAsync();
        }

    }
}