using AutoMapper;
using PZ9_Mod.DataTransferObjects;
using PZ9_Mod.Models;
using PZ9_Mod.Repositories;

namespace PZ9_Mod.Services
{
    public class RecipeService : IRecipeService
    {
        private readonly IRecipeRepository _recipeRepository;
        private readonly IMapper _mapper;

        public RecipeService(IRecipeRepository recipeRepository, IMapper mapper)
        {
            _recipeRepository = recipeRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<RecipeDTO>> GetAllRecipesAsync()
        {
            var recipes = await _recipeRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<RecipeDTO>>(recipes);
        }

        public async Task<RecipeDetailsDTO?> GetRecipeByIdAsync(int id)
        {
            var recipe = await _recipeRepository.GetRecipeWithDetailsAsync(id);
            if (recipe == null)
                return null;

            return _mapper.Map<RecipeDetailsDTO>(recipe);
        }

        public async Task<RecipeDTO> CreateRecipeAsync(CreateRecipeDTO createDto)
        {
            var recipe = _mapper.Map<Recipe>(createDto);
            await _recipeRepository.AddAsync(recipe);

            await _recipeRepository.SaveChangesAsync();

            return _mapper.Map<RecipeDTO>(recipe);
        }

        public async Task<bool> UpdateRecipeAsync(int id, UpdateRecipeDTO updateDto)
        {
            var recipe = await _recipeRepository.GetByIdAsync(id);
            if (recipe == null)
                return false;

            _mapper.Map(updateDto, recipe);
            recipe.UpdatedAt = DateTime.UtcNow;

            _recipeRepository.Update(recipe);
            return true;
        }

        public async Task<bool> DeleteRecipeAsync(int id)
        {
            var recipe = await _recipeRepository.GetByIdAsync(id);
            if (recipe == null)
                return false;

            _recipeRepository.Remove(recipe);
            return true;
        }

        public async Task<IEnumerable<RecipeDTO>> GetQuickRecipesAsync(int maxCookingTime)
        {
            var recipes = await _recipeRepository.GetByCookingTimeLessThanAsync(maxCookingTime);
            return _mapper.Map<IEnumerable<RecipeDTO>>(recipes);
        }
    }
}
