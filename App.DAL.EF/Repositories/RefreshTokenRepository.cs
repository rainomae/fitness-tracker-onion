using App.Contracts.DAL.Repositories;
using App.Domain.Identity;
using Base.DAL;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class RefreshTokenRepository : BaseEntityRepository<AppRefreshToken, Guid, AppDbContext>, IRefreshTokenRepository
{
    public RefreshTokenRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<AppRefreshToken?> GetByTokenAsync(string token)
    {
        return await GetQuery()
            .FirstOrDefaultAsync(rt => rt.RefreshToken == token || rt.PreviousRefreshToken == token);
    }

    public async Task<IEnumerable<AppRefreshToken>> GetByUserIdAsync(Guid userId)
    {
        return await GetQuery()
            .Where(rt => rt.AppUserId == userId)
            .ToListAsync();
    }
}
