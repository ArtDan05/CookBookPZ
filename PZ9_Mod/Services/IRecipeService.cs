using PZ9_Mod.DataTransferObjects;

namespace PZ9_Mod.Services
{
    public interface IRecipeService
    {
        Task<IEnumerable<RecipeDTO>> GetAllRecipesAsync();
        Task<RecipeDetailsDTO?> GetRecipeByIdAsync(int id);
        Task<RecipeDTO> CreateRecipeAsync(CreateRecipeDTO createDto);
        Task<bool> UpdateRecipeAsync(int id, UpdateRecipeDTO updateDto);
        Task<bool> DeleteRecipeAsync(int id);
        Task<IEnumerable<RecipeDTO>> GetQuickRecipesAsync(int maxCookingTime);
    }
}
