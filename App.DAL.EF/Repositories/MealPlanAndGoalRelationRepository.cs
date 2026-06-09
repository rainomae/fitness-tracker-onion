using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;

namespace App.DAL.EF.Repositories;

public class MealPlanAndGoalRelationRepository : BaseEntityRepository<MealPlanAndGoalRelation, Guid, AppDbContext>, IMealPlanAndGoalRelationRepository
{
    public MealPlanAndGoalRelationRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}
