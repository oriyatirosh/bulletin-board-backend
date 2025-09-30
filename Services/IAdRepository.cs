using BulletinBoardApi.Models;

namespace BulletinBoardApi.Services
{
    public interface IAdRepository
    {
        Task<IEnumerable<Ad>> GetAllAsync();
        Task<Ad?> GetByIdAsync(Guid id);
        Task AddAsync(Ad ad);
        Task UpdateAsync(Ad ad);
        Task DeleteAsync(Guid id);
    }
}
