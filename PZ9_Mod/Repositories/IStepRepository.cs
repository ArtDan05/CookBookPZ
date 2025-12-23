using PZ9_Mod.Models;

namespace PZ9_Mod.Repositories
{
    public interface IStepRepository : IRepository<Step>
    {
        Task<IEnumerable<Step>> GetStepsByRecipeIdAsync(int recipeId);
        Task<Step?> GetNextStepAsync(int recipeId, int currentOrder);
    }
}
