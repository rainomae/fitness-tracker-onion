using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;

namespace App.DAL.EF.Repositories;

public class IngredientRepository : BaseEntityRepository<Ingredient, Guid, AppDbContext>, IIngredientRepository
{
    public IngredientRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}
