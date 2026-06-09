using App.Domain;
using App.DTO.v1;
using Base.Domain;

namespace App.BLL.Mappers;

public static class IngredientMapper
{
    public static IngredientDto ToDto(Ingredient entity)
    {
        return new IngredientDto
        {
            Id = entity.Id,
            IngredientName = entity.IngredientName.ToString(),
            IngredientDesc = entity.IngredientDesc?.ToString(),
            Kcal_100g = entity.Kcal_100g,
            Protein_100g = entity.Protein_100g,
            Fat_100g = entity.Fat_100g,
            Carbs_100g = entity.Carbs_100g
        };
    }

    public static Ingredient ToEntity(IngredientDto dto)
    {
        return new Ingredient
        {
            Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
            IngredientName = new LangStr(dto.IngredientName),
            IngredientDesc = dto.IngredientDesc != null ? new LangStr(dto.IngredientDesc) : null,
            Kcal_100g = dto.Kcal_100g,
            Protein_100g = dto.Protein_100g,
            Fat_100g = dto.Fat_100g,
            Carbs_100g = dto.Carbs_100g
        };
    }

    public static void UpdateEntity(Ingredient entity, IngredientDto dto)
    {
        entity.IngredientName = new LangStr(dto.IngredientName);
        entity.IngredientDesc = dto.IngredientDesc != null ? new LangStr(dto.IngredientDesc) : null;
        entity.Kcal_100g = dto.Kcal_100g;
        entity.Protein_100g = dto.Protein_100g;
        entity.Fat_100g = dto.Fat_100g;
        entity.Carbs_100g = dto.Carbs_100g;
    }
}
