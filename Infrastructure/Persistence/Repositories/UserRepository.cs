using Secure_File_Transfer.Application.Interfaces;
using Secure_File_Transfer.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Secure_File_Transfer.Infrastructure.Persistence.Repositories
{
    public class UserRepository(ApplicationDbContext _context) : IUserRepository
    {
        public async Task<UserEntity?> GetByIdAsync(Guid id) =>
            await _context.Users.FindAsync(id);

        public async Task<IEnumerable<UserEntity>> GetAllAsync() =>
            await _context.Users.ToListAsync();

        public async Task<IEnumerable<UserEntity>> FindAsync(System.Linq.Expressions.Expression<Func<UserEntity, bool>> predicate) =>
            await _context.Users.Where(predicate).ToListAsync();

        public async Task AddAsync(UserEntity entity) =>
            await _context.AddAsync(entity);

        public async Task AddRangeAsync(IEnumerable<UserEntity> entities) =>
            await _context.AddRangeAsync(entities);

        public Task UpdateAsync(UserEntity entity)
        {
            _context.Update(entity);
            return Task.CompletedTask;
        }

        public Task RemoveAsync(UserEntity entity) {
            _context.Remove(entity);
            return Task.CompletedTask;
        }

        public Task RemoveRangeAsync(IEnumerable<UserEntity> entities)
        {
            _context.RemoveRange(entities);
            return Task.CompletedTask;
        }

        public async Task<UserEntity?> GetByEmailAsync(string email) =>
            await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

    }
}