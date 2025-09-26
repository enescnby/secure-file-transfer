using Secure_File_Transfer.Domain.Entities;

namespace Secure_File_Transfer.Application.Interfaces
{
    public interface IUserRepository : IRepository<UserEntity>
    {
        Task<UserEntity?> GetByEmailAsync(string email);   
    }
}