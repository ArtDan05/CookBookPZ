using AutoMapper;
using PZ9_Mod.DataTransferObjects;
using PZ9_Mod.Models;

namespace PZ9_Mod.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Recipe, RecipeDTO>();
            CreateMap<CreateRecipeDTO, Recipe>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

            CreateMap<UpdateRecipeDTO, Recipe>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

            CreateMap<Recipe, RecipeDetailsDTO>()
                .IncludeBase<Recipe, RecipeDTO>();

            CreateMap<Ingredient, IngredientDTO>();
            CreateMap<CreateIngredientDTO, Ingredient>();

            CreateMap<Step, StepDTO>();
            CreateMap<CreateStepDTO, Step>();
        }
    }
}
