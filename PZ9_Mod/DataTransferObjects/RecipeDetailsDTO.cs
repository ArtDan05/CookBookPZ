namespace PZ9_Mod.DataTransferObjects
{
    public class RecipeDetailsDTO : RecipeDTO
    {
        public List<IngredientDTO> Ingredients { get; set; } = new();
        public List<StepDTO> Steps { get; set; } = new();
    }
}
