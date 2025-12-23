using System.ComponentModel.DataAnnotations;

namespace PZ9_Mod.DataTransferObjects
{
    public class CreateStepDTO
    {
        [Required]
        [Range(1, 100)]
        public int Order { get; set; }

        [Required]
        [MaxLength(500)]
        public string Instruction { get; set; }

        public int RecipeId { get; set; }
    }
}
