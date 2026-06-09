using App.Domain;
using Base.Contracts;

namespace App.Contracts.DAL.Repositories;

public interface IIngredientRepository : IBaseRepository<Ingredient, Guid>
{
}
