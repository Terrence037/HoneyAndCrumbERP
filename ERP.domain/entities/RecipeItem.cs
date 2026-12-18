namespace ERP.domain.entities;

public class RecipeItem
{
    public int RecipeItemId { get; set; }
    public int ProductId { get; set; }           // Finished Menu item
    public int IngredientProductId { get; set; } // Raw Ingredient item
    public decimal QuantityRequired { get; set; }

    public Product Product { get; set; } = null!;
    public Product Ingredient { get; set; } = null!;
}