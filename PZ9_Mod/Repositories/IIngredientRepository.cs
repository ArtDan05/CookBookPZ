using PZ9_Mod.Models;

namespace PZ9_Mod.Repositories
{
    public interface IIngredientRepository : IRepository<Ingredient>
    {
        Task<IEnumerable<Ingredient>> GetByRecipeIdAsync(int recipeId);
        Task<IEnumerable<Ingredient>> SearchByNameAsync(string name);
    }
}
