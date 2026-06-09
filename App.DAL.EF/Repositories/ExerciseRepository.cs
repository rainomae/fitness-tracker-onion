using App.Contracts.DAL.Repositories;
using App.Domain;
using Base.DAL;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Repositories;

public class ExerciseRepository : BaseEntityRepository<Exercise, Guid, AppDbContext>, IExerciseRepository
{
    public ExerciseRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<Exercise>> AllAsync(string? userId = null)
    {
        return await GetQuery()
            .Where(e => e.DeleteTime == null)
            .ToListAsync();
    }
}
