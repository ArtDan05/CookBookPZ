using Microsoft.EntityFrameworkCore;
using PZ9_Mod.Models;
using System.Linq.Expressions;

namespace PZ9_Mod.Repositories
{
    public class RecipeRepository : RepositoryBase<Recipe>, IRecipeRepository
    {
        public RecipeRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Recipe>> GetRecipesWithIngredientsAsync()
        {
            return await _context.Recipes
                .Include(r => r.Ingredients)
                .ToListAsync();
        }

        public async Task<Recipe?> GetRecipeWithDetailsAsync(int id)
        {
            return await _context.Recipes
                .Include(r => r.Ingredients)
                .Include(r => r.Steps)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Recipe>> GetByCookingTimeLessThanAsync(int maxTime)
        {
            return await _context.Recipes
                .Where(r => r.CookingTime <= maxTime)
                .OrderBy(r => r.CookingTime)
                .ToListAsync();
        }
    }
}
