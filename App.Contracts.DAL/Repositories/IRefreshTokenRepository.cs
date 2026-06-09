using App.Domain.Identity;
using Base.Contracts;

namespace App.Contracts.DAL.Repositories;

public interface IRefreshTokenRepository : IBaseRepository<AppRefreshToken, Guid>
{
    Task<AppRefreshToken?> GetByTokenAsync(string token);
    Task<IEnumerable<AppRefreshToken>> GetByUserIdAsync(Guid userId);
}
