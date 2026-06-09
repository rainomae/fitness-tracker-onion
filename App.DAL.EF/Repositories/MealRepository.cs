using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class MealRepository : BaseEntityRepository<Meal, Guid, AppDbContext>, IMealRepository
{
    public MealRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<Meal>> AllAsync(Guid userId)
    {
        return await GetQuery()
            .Where(m => m.DeleteTime == null && m.UserId == userId)
            .Include(m => m.IngredientsInMeal)
                .ThenInclude(i => i.Ingredient)
            .ToListAsync();
    }
}
