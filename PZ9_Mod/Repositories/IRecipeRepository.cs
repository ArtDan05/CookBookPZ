using PZ9_Mod.Models;

namespace PZ9_Mod.Repositories
{
    public interface IRecipeRepository : IRepository<Recipe>
    {
        Task<IEnumerable<Recipe>> GetRecipesWithIngredientsAsync();
        Task<Recipe?> GetRecipeWithDetailsAsync(int id);
        Task<IEnumerable<Recipe>> GetByCookingTimeLessThanAsync(int maxTime);
    }
}
