using Microsoft.AspNetCore.Mvc;
using PZ9_Mod.DataTransferObjects;
using PZ9_Mod.ExceptionHandler;
using PZ9_Mod.Services;

namespace PZ9_Mod.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecipesController : ControllerBase
    {
        private readonly IRecipeService _recipeService;
        private readonly ILogger<RecipesController> _logger;

        public RecipesController(IRecipeService recipeService, ILogger<RecipesController> logger)
        {
            _recipeService = recipeService;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<RecipeDTO>>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var recipes = await _recipeService.GetAllRecipesAsync();
            return Ok(ApiResponse<IEnumerable<RecipeDTO>>.Ok(recipes));
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<RecipeDetailsDTO>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public async Task<IActionResult> GetById(int id)
        {
            var recipe = await _recipeService.GetRecipeByIdAsync(id);
            if (recipe == null)
            {
                _logger.LogWarning("Рецепт с ID {Id} не найден", id);
                return NotFound(ApiResponse<object>.Fail("Рецепт не найден"));
            }

            return Ok(ApiResponse<RecipeDetailsDTO>.Ok(recipe));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<RecipeDTO>), 201)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        public async Task<IActionResult> Create([FromBody] CreateRecipeDTO createDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(ApiResponse<object>.Fail("Ошибка валидации", errors));
            }

            var recipe = await _recipeService.CreateRecipeAsync(createDto);

            _logger.LogInformation("Создан новый рецепт: {Title} (ID: {Id})", recipe.Title, recipe.Id);

            return CreatedAtAction(nameof(GetById), new { id = recipe.Id },
                ApiResponse<RecipeDTO>.Ok(recipe, "Рецепт успешно создан"));
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), 204)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateRecipeDTO updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<object>.Fail("Ошибка валидации"));

            var result = await _recipeService.UpdateRecipeAsync(id, updateDto);
            if (!result)
                return NotFound(ApiResponse<object>.Fail("Рецепт не найден"));

            _logger.LogInformation("Рецепт с ID {Id} обновлен", id);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), 204)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _recipeService.DeleteRecipeAsync(id);
            if (!result)
                return NotFound(ApiResponse<object>.Fail("Рецепт не найден"));

            _logger.LogInformation("Рецепт с ID {Id} удален", id);
            return NoContent();
        }

        [HttpGet("quick/{maxTime}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<RecipeDTO>>), 200)]
        public async Task<IActionResult> GetQuickRecipes(int maxTime)
        {
            if (maxTime <= 0)
                return BadRequest(ApiResponse<object>.Fail("Максимальное время должно быть больше 0"));

            var recipes = await _recipeService.GetQuickRecipesAsync(maxTime);
            return Ok(ApiResponse<IEnumerable<RecipeDTO>>.Ok(recipes));
        }
    }
}
