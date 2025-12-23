using System.ComponentModel.DataAnnotations;

namespace PZ9_Mod.DataTransferObjects
{
    public class CreateRecipeDTO
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Range(1, 1440)]
        public int CookingTime { get; set; }

        [Range(1, 50)]
        public int Servings { get; set; }
    }
}
