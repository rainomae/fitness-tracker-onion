using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;

namespace App.DAL.EF.Repositories;

public class ExerciseInWorkoutRepository : BaseEntityRepository<ExerciseInWorkout, Guid, AppDbContext>, IExerciseInWorkoutRepository
{
    public ExerciseInWorkoutRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}
