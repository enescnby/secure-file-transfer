using Microsoft.EntityFrameworkCore;
using Secure_File_Transfer.Application.Interfaces;
using Secure_File_Transfer.Domain.Entities;

namespace Secure_File_Transfer.Infrastructure.Persistence.Repositories
{
    public class FileRepository(ApplicationDbContext _context) : IFileRepository
    {
        public async Task<FileEntity?> GetByIdAsync(Guid id) =>
            await _context.Files.FirstOrDefaultAsync(f => f.FileId == id);

        public async Task<IEnumerable<FileEntity>> GetAllAsync() =>
            await _context.Files.ToListAsync();

        public async Task<IEnumerable<FileEntity>> FindAsync(System.Linq.Expressions.Expression<Func<FileEntity, bool>> predicate) =>
            await _context.Files.Where(predicate).ToListAsync();

        public async Task AddAsync(FileEntity entity)
        {
            await _context.Files.AddAsync(entity);
            await _context.SaveChangesAsync();
        }
            

        public async Task AddRangeAsync(IEnumerable<FileEntity> entities)
        {
            await _context.Files.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }
            

        public async Task RemoveAsync(FileEntity entity)
        {
            _context.Files.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveRangeAsync(IEnumerable<FileEntity> entities)
        {
            _context.Files.RemoveRange(entities);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(FileEntity entity)
        {
            _context.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<FileEntity>> GetByOwnerIdAsync(Guid ownerId) =>
            await _context.Files.Where(f => f.OwnerId == ownerId).ToListAsync();

        public async Task<IEnumerable<FileEntity>> GetSharedFilesByOwnerIdAsync(Guid ownerId) =>
            await _context.Files
                .Where(f => f.OwnerId == ownerId && f.Shares.Any())
                .Include(f => f.Shares)
                .ThenInclude(s => s.SharedWithUser)
                .ToListAsync();

        public async Task<IEnumerable<FileEntity>> GetExpiredFilesByOwnerIdAsync(Guid ownerId) =>
            await _context.Files.Where(f => f.OwnerId == ownerId && f.ExpirationTime <= DateTime.UtcNow)
                                .ToListAsync();

        public async Task<IEnumerable<FileEntity>> GetAllExpiredFilesAsync() =>
            await _context.Files.Where(f => f.ExpirationTime <= DateTime.UtcNow).ToListAsync();

        public async Task<FileEntity?> GetByHashAsync(string hash) =>
            await _context.Files.FirstOrDefaultAsync(f => f.FileHash == hash);

        public async Task IncrementDownloadCountAsync(Guid fileId)
        {
            var file = await _context.Files.FindAsync(fileId)
                        ?? throw new KeyNotFoundException("File share not found");
            file.DownloadCount++;
            file.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        public async Task SetAvailabilityAsync(Guid fileId, bool isAvailable)
        {
            var file = await _context.Files.FindAsync(fileId)
                        ?? throw new KeyNotFoundException("File share not found");
            file.IsAvailable = isAvailable;
            file.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }
}