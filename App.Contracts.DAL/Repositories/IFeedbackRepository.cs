using App.Domain;
using Base.Contracts;

namespace App.Contracts.DAL.Repositories;

public interface IFeedbackRepository : IBaseRepository<Feedback, Guid>
{
    Task<IEnumerable<Feedback>> AllForUserAsync(Guid userId);
}
