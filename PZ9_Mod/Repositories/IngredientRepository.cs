using Microsoft.EntityFrameworkCore;
using PZ9_Mod.Models;

namespace PZ9_Mod.Repositories
{
    public class IngredientRepository : RepositoryBase<Ingredient>, IIngredientRepository
    {
        public IngredientRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Ingredient>> GetByRecipeIdAsync(int recipeId)
        {
            return await _context.Ingredients
                .Where(i => i.RecipeId == recipeId)
                .OrderBy(i => i.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Ingredient>> SearchByNameAsync(string name)
        {
            return await _context.Ingredients
                .Where(i => i.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToListAsync();
        }
    }
}
