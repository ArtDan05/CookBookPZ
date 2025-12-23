using Microsoft.EntityFrameworkCore;
using PZ9_Mod.Models;

namespace PZ9_Mod.Repositories
{
    public class StepRepository : RepositoryBase<Step>, IStepRepository
    {
        public StepRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Step>> GetStepsByRecipeIdAsync(int recipeId)
        {
            return await _context.Steps
                .Where(s => s.RecipeId == recipeId)
                .OrderBy(s => s.Order)
                .ToListAsync();
        }

        public async Task<Step?> GetNextStepAsync(int recipeId, int currentOrder)
        {
            return await _context.Steps
                .Where(s => s.RecipeId == recipeId && s.Order > currentOrder)
                .OrderBy(s => s.Order)
                .FirstOrDefaultAsync();
        }
    }
}
