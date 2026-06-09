using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class MealEntryRepository : BaseEntityRepository<MealEntry, Guid, AppDbContext>, IMealEntryRepository
{
    public MealEntryRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<MealEntry>> AllAsync(Guid userId)
    {
        return await GetQuery()
            .Where(me => me.DeleteTime == null && me.UserId == userId)
            .Include(me => me.Meal)
                .ThenInclude(m => m!.IngredientsInMeal)
                    .ThenInclude(i => i.Ingredient)
            .ToListAsync();
    }
}
