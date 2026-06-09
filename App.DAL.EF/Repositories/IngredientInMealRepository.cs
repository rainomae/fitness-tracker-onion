using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;

namespace App.DAL.EF.Repositories;

public class IngredientInMealRepository : BaseEntityRepository<IngredientInMeal, Guid, AppDbContext>, IIngredientInMealRepository
{
    public IngredientInMealRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}
