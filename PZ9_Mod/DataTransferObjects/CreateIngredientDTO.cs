using System.ComponentModel.DataAnnotations;

namespace PZ9_Mod.DataTransferObjects
{
    public class CreateIngredientDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(50)]
        public string Quantity { get; set; }

        public int RecipeId { get; set; }
    }
}
