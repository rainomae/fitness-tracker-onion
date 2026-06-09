namespace App.DTO.v1;

public class IngredientDto
{
    public Guid Id { get; set; }
    public string IngredientName { get; set; } = default!;
    public string? IngredientDesc { get; set; }
    public decimal Kcal_100g { get; set; }
    public decimal Protein_100g { get; set; }
    public decimal Fat_100g { get; set; }
    public decimal Carbs_100g { get; set; }
}
